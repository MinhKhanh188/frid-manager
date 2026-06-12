using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Timing;
using Abp.UI;
using Dapper;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner.Lifecycle.Dto;
using MiniExcelLibs;

namespace MEFOBASE.RfidOwner.Lifecycle
{
    public class LifecycleMonitorAppService : MEFOBASEAppServiceBase, ILifecycleMonitorAppService
    {
        private readonly IRfidRepositoryBase<RfidCard> _rfidRepository;

        public LifecycleMonitorAppService(IRfidRepositoryBase<RfidCard> rfidRepository)
        {
            _rfidRepository = rfidRepository;
        }

        public async Task<CardLifecycleTraceResultDto> GetCardLifecycleTraceAsync(GetCardLifecycleTraceInputDto input)
        {
            if (string.IsNullOrEmpty(input.Serial) && string.IsNullOrEmpty(input.EtagNumber))
            {
                throw new UserFriendlyException("Please specify either Serial or EtagNumber to trace card lifecycle.");
            }

            var masterQuery = @"
                SELECT 
                    c.serial as Serial,
                    c.etag_number as EtagNumber,
                    g.goods_name as GoodsName,
                    c.stock_status as StockStatus,
                    o.org_name as CurrentOrgName,
                    c.instock_at as InstockAt,
                    c.expiry_date as ExpiryDate
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization o ON c.current_org_id = o.org_id
                WHERE (@Serial IS NULL OR c.serial = @Serial)
                  AND (@EtagNumber IS NULL OR c.etag_number = @EtagNumber)
                LIMIT 1";

            var masters = await _rfidRepository.ExecuteQueryAsync<CardLifecycleMasterDto>(
                masterQuery, 
                new 
                { 
                    Serial = string.IsNullOrEmpty(input.Serial) ? null : input.Serial, 
                    EtagNumber = string.IsNullOrEmpty(input.EtagNumber) ? null : input.EtagNumber 
                });

            var master = masters.FirstOrDefault();
            if (master == null)
            {
                throw new UserFriendlyException("RFID card not found.");
            }

            var configQuery = @"
                SELECT value 
                FROM rfid_owner.domain_value 
                WHERE domain_type = 'RFID_CONFIG' AND code = 'NEAR_EXPIRY_DAYS' 
                LIMIT 1";

            var configValues = await _rfidRepository.ExecuteQueryAsync<string>(configQuery);
            var configValue = configValues.FirstOrDefault();
            int nearExpiryDays = 30;
            if (!string.IsNullOrEmpty(configValue) && int.TryParse(configValue, out int parsedDays))
            {
                nearExpiryDays = parsedDays;
            }

            master.IsNearExpiry = master.ExpiryDate.HasValue && master.ExpiryDate.Value <= Clock.Now.AddDays(nearExpiryDays);

            var historyQuery = @"
                SELECT 
                    l.old_stock_status as OldStatus,
                    l.new_stock_status as NewStatus,
                    l.changed_at as ChangedAt,
                    s.staff_name as ChangedByName,
                    l.ref_order_id as RefOrderId,
                    l.ref_movement_id as RefMovementId
                FROM rfid_owner.card_lifecycle_log l
                LEFT JOIN rfid_owner.staff s ON l.changed_by = s.staff_id
                WHERE l.serial = @Serial OR l.etag_number = @EtagNumber
                ORDER BY l.changed_at ASC";

            var history = await _rfidRepository.ExecuteQueryAsync<CardLifecycleHistoryItemDto>(
                historyQuery, 
                new { Serial = master.Serial, EtagNumber = master.EtagNumber });

            return new CardLifecycleTraceResultDto
            {
                Master = master,
                History = history
            };
        }

        public async Task<LifecycleStatisticsResultDto> GetLifecycleStatisticsAsync(GetLifecycleStatisticsInputDto input)
        {
            var parameters = new DynamicParameters();
            var whereClauses = new List<string>();

            if (input.OrgIds != null && input.OrgIds.Count > 0)
            {
                whereClauses.Add("c.current_org_id = ANY(@OrgIds)");
                parameters.Add("OrgIds", input.OrgIds);
            }
            if (input.GoodsIds != null && input.GoodsIds.Count > 0)
            {
                whereClauses.Add("c.goods_id = ANY(@GoodsIds)");
                parameters.Add("GoodsIds", input.GoodsIds);
            }
            if (input.FromDate.HasValue)
            {
                whereClauses.Add("l.changed_at >= @FromDate");
                parameters.Add("FromDate", input.FromDate.Value);
            }
            if (input.ToDate.HasValue)
            {
                whereClauses.Add("l.changed_at <= @ToDate");
                parameters.Add("ToDate", input.ToDate.Value);
            }

            string whereSql = whereClauses.Count > 0 ? " AND " + string.Join(" AND ", whereClauses) : "";

            // 1. StatusDistribution
            string statusSql = $@"
                SELECT c.stock_status as StockStatus, COUNT(*) as Count
                FROM rfid_owner.card_lifecycle_log l
                JOIN rfid_owner.rfid_card c ON c.card_id = l.card_id
                WHERE 1=1 {whereSql}
                GROUP BY c.stock_status";

            var statusDistribution = await _rfidRepository.ExecuteQueryAsync<StatusCountDto>(statusSql, parameters);

            // 2. OrgDistribution
            string orgSql = $@"
                SELECT o.org_name as OrgName, COUNT(DISTINCT l.card_id) as Count
                FROM rfid_owner.card_lifecycle_log l
                JOIN rfid_owner.rfid_card c ON c.card_id = l.card_id
                JOIN rfid_owner.organization o ON o.org_id = c.current_org_id
                WHERE 1=1 {whereSql}
                GROUP BY o.org_name";

            var orgDistribution = await _rfidRepository.ExecuteQueryAsync<OrgCountDto>(orgSql, parameters);

            // 3. Trend
            string truncTrunc = "day";
            string formatStr = "DD/MM/YYYY";
            if (!string.IsNullOrEmpty(input.Granularity))
            {
                if (input.Granularity.Equals("Weekly", StringComparison.OrdinalIgnoreCase))
                {
                    truncTrunc = "week";
                    formatStr = "IYYY-IW";
                }
                else if (input.Granularity.Equals("Monthly", StringComparison.OrdinalIgnoreCase))
                {
                    truncTrunc = "month";
                    formatStr = "MM/YYYY";
                }
            }

            string trendSql = $@"
                SELECT TO_CHAR(DATE_TRUNC('{truncTrunc}', l.changed_at), '{formatStr}') as PeriodLabel, COUNT(*) as Count
                FROM rfid_owner.card_lifecycle_log l
                JOIN rfid_owner.rfid_card c ON c.card_id = l.card_id
                WHERE 1=1 {whereSql}
                GROUP BY DATE_TRUNC('{truncTrunc}', l.changed_at)
                ORDER BY DATE_TRUNC('{truncTrunc}', l.changed_at)";

            var trendPoints = await _rfidRepository.ExecuteQueryAsync<TrendPointDto>(trendSql, parameters);

            // 4. NearExpiryCards
            var expiryClauses = new List<string>();
            var expiryParams = new DynamicParameters();

            if (input.OrgIds != null && input.OrgIds.Count > 0)
            {
                expiryClauses.Add("c.current_org_id = ANY(@OrgIds)");
                expiryParams.Add("OrgIds", input.OrgIds);
            }
            if (input.GoodsIds != null && input.GoodsIds.Count > 0)
            {
                expiryClauses.Add("c.goods_id = ANY(@GoodsIds)");
                expiryParams.Add("GoodsIds", input.GoodsIds);
            }

            string expiryWhereSql = expiryClauses.Count > 0 ? " AND " + string.Join(" AND ", expiryClauses) : "";

            var nearExpiryConfigQuery = @"
                SELECT value 
                FROM rfid_owner.domain_value 
                WHERE domain_type = 'RFID_CONFIG' AND code = 'NEAR_EXPIRY_DAYS' 
                LIMIT 1";

            var nearExpiryValues = await _rfidRepository.ExecuteQueryAsync<string>(nearExpiryConfigQuery);
            var nearExpiryVal = nearExpiryValues.FirstOrDefault();
            int nearExpiryLimit = 30;
            if (!string.IsNullOrEmpty(nearExpiryVal) && int.TryParse(nearExpiryVal, out int parsedLimit))
            {
                nearExpiryLimit = parsedLimit;
            }

            string expiryCountSql = $@"
                SELECT COUNT(1)
                FROM rfid_owner.rfid_card c
                WHERE c.expiry_date IS NOT NULL
                  AND c.expiry_date <= NOW() + INTERVAL '{nearExpiryLimit} days'
                  {expiryWhereSql}";

            string expiryDataSql = $@"
                SELECT 
                    c.serial as Serial,
                    b.etag_number as EtagNumber,
                    g.goods_name as GoodsName,
                    o.org_name as OrgName,
                    c.expiry_date as ExpiryDate
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.card_etag_binding b ON b.card_id = c.card_id AND b.is_active = true
                LEFT JOIN rfid_owner.goods g ON g.goods_id = c.goods_id
                LEFT JOIN rfid_owner.organization o ON o.org_id = c.current_org_id
                WHERE c.expiry_date IS NOT NULL
                  AND c.expiry_date <= NOW() + INTERVAL '{nearExpiryLimit} days'
                  {expiryWhereSql}
                ORDER BY c.expiry_date ASC
                OFFSET @SkipCount LIMIT @MaxResultCount";

            expiryParams.Add("SkipCount", input.SkipCount);
            expiryParams.Add("MaxResultCount", input.MaxResultCount);

            var expiryTotalCountList = await _rfidRepository.ExecuteQueryAsync<long>(expiryCountSql, expiryParams);
            long expiryTotalCount = expiryTotalCountList.FirstOrDefault();

            var expiryItems = await _rfidRepository.ExecuteQueryAsync<NearExpiryCardDto>(expiryDataSql, expiryParams);

            var nearExpiryCardsResult = new PagedResultDto<NearExpiryCardDto>((int)expiryTotalCount, expiryItems);

            return new LifecycleStatisticsResultDto
            {
                StatusDistribution = statusDistribution,
                OrgDistribution = orgDistribution,
                Trend = trendPoints,
                NearExpiryCards = nearExpiryCardsResult
            };
        }

        public async Task<byte[]> ExportLifecycleReportAsync(ExportLifecycleReportInputDto input)
        {
            var parameters = new DynamicParameters();
            var whereClauses = new List<string>();

            if (input.OrgIds != null && input.OrgIds.Count > 0)
            {
                whereClauses.Add("c.current_org_id = ANY(@OrgIds)");
                parameters.Add("OrgIds", input.OrgIds);
            }
            if (input.GoodsIds != null && input.GoodsIds.Count > 0)
            {
                whereClauses.Add("c.goods_id = ANY(@GoodsIds)");
                parameters.Add("GoodsIds", input.GoodsIds);
            }
            if (input.FromDate.HasValue)
            {
                whereClauses.Add("l.changed_at >= @FromDate");
                parameters.Add("FromDate", input.FromDate.Value);
            }
            if (input.ToDate.HasValue)
            {
                whereClauses.Add("l.changed_at <= @ToDate");
                parameters.Add("ToDate", input.ToDate.Value);
            }

            string whereSql = whereClauses.Count > 0 ? " AND " + string.Join(" AND ", whereClauses) : "";

            string dataSql = $@"
                SELECT DISTINCT ON (c.card_id)
                  c.serial as Serial, b.etag_number as EtagNumber, g.goods_name as GoodsName,
                  l.old_stock_status as OldStatus, l.new_stock_status as NewStatus, l.changed_at as ChangedAt,
                  s.staff_name as ChangedByName,
                  o.org_name as OrgName, l.ref_order_id as RefOrderId
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.card_etag_binding b ON b.card_id = c.card_id AND b.is_active = true
                LEFT JOIN rfid_owner.goods g ON g.goods_id = c.goods_id
                LEFT JOIN rfid_owner.organization o ON o.org_id = c.current_org_id
                LEFT JOIN rfid_owner.card_lifecycle_log l ON l.card_id = c.card_id
                LEFT JOIN rfid_owner.staff s ON s.staff_id = l.changed_by
                WHERE 1=1 {whereSql}
                ORDER BY c.card_id, l.changed_at DESC";

            var data = await _rfidRepository.ExecuteQueryAsync<ExportRowDto>(dataSql, parameters);

            var items = new List<Dictionary<string, object>>();
            int stt = 1;
            foreach (var row in data)
            {
                items.Add(new Dictionary<string, object>()
                {
                    { L("No."), stt++ },
                    { L("Serial"), row.Serial },
                    { L("EtagNumber"), row.EtagNumber },
                    { L("GoodsName"), row.GoodsName },
                    { L("OldStatus"), row.OldStatus },
                    { L("NewStatus"), row.NewStatus },
                    { L("ChangedAt"), row.ChangedAt?.ToString("dd/MM/yyyy HH:mm:ss") },
                    { L("ChangedByName"), row.ChangedByName },
                    { L("OrgName"), row.OrgName },
                    { L("RefOrderId"), row.RefOrderId }
                });
            }

            using (var stream = new MemoryStream())
            {
                stream.SaveAs(items);
                return stream.ToArray();
            }
        }

        private class ExportRowDto
        {
            public string Serial { get; set; }
            public string EtagNumber { get; set; }
            public string GoodsName { get; set; }
            public short? OldStatus { get; set; }
            public short? NewStatus { get; set; }
            public DateTime? ChangedAt { get; set; }
            public string ChangedByName { get; set; }
            public string OrgName { get; set; }
            public long? RefOrderId { get; set; }
        }
    }
}
