using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.UI;
using MiniExcelLibs;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner.Reports.Dto;
using MEFOBASE.RfidOwner;

namespace MEFOBASE.RfidOwner.Reports
{
    [AbpAuthorize]
    public class ReportAppService : MEFOBASEAppServiceBase, IReportAppService
    {
        private readonly IRfidRepositoryBase<InventoryBalance> _balanceRepository;
        private readonly IRfidRepositoryBase<InventoryOrder> _orderRepository;

        public ReportAppService(
            IRfidRepositoryBase<InventoryBalance> balanceRepository,
            IRfidRepositoryBase<InventoryOrder> orderRepository)
        {
            _balanceRepository = balanceRepository;
            _orderRepository = orderRepository;
        }

        // --- UC-20A: Current inventory_balance filtered ---
        public async Task<PagedResultDto<InventoryBalanceReportDto>> GetInventoryBalanceReportAsync(GetInventoryBalanceReportInput input)
        {
            var where = @"
                WHERE (@OrgCode IS NULL OR o.org_code = @OrgCode)
                  AND (@GoodsCode IS NULL OR g.goods_code = @GoodsCode)
                  AND (@StockStatus IS NULL OR b.stock_status = @StockStatus)
                  AND (@UpdatedAtFrom::timestamptz IS NULL OR b.updated_at >= @UpdatedAtFrom::timestamptz)
                  AND (@UpdatedAtTo::timestamptz IS NULL OR b.updated_at <= @UpdatedAtTo::timestamptz)";

            var countSql = $@"
                SELECT COUNT(1) FROM rfid_owner.inventory_balance b
                LEFT JOIN rfid_owner.organization o ON b.org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON b.goods_id = g.goods_id
                {where}";

            var total = await _balanceRepository.ExecuteQueryAsync<int>(countSql, input);
            if (total.Count == 0 || total[0] == 0) return new PagedResultDto<InventoryBalanceReportDto>(0, new List<InventoryBalanceReportDto>());

            var dataSql = $@"
                SELECT
                    o.org_name AS OrgName,
                    g.goods_name AS GoodsName,
                    p.org_name AS ProviderName,
                    b.goods_status AS GoodsStatus,
                    b.stock_status AS StockStatus,
                    b.quantity AS Quantity,
                    b.available_quantity AS AvailableQuantity,
                    b.updated_at AS UpdatedAt
                FROM rfid_owner.inventory_balance b
                LEFT JOIN rfid_owner.organization o ON b.org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON b.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization p ON b.provider_org_id = p.org_id
                {where}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "b.updated_at DESC" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _balanceRepository.ExecuteQueryAsync<InventoryBalanceReportDto>(dataSql, input);
            return new PagedResultDto<InventoryBalanceReportDto>(total[0], items);
        }

        // --- UC-20B: Point-in-time snapshot from card_lifecycle_log ---
        public async Task<PagedResultDto<InventorySnapshotReportDto>> GetInventorySnapshotReportAsync(GetInventorySnapshotReportInput input)
        {
            // Find each card's last known state at or before SnapshotDate
            // Group by new_org_id + goods_id + new_stock_status to get counts
            var where = @"
                WHERE (@OrgCode IS NULL OR o.org_code = @OrgCode)
                  AND (@GoodsCode IS NULL OR g.goods_code = @GoodsCode)";

            var snapshotCte = @"
                WITH latest_per_card AS (
                    SELECT DISTINCT ON (card_id)
                        card_id,
                        new_org_id,
                        new_stock_status,
                        changed_at
                    FROM rfid_owner.card_lifecycle_log
                    WHERE (@SnapshotDate::timestamptz IS NULL OR changed_at <= @SnapshotDate::timestamptz)
                    ORDER BY card_id, changed_at DESC
                )";

            var countSql = $@"
                {snapshotCte}
                SELECT COUNT(DISTINCT (l.new_org_id, c.goods_id, l.new_stock_status))
                FROM latest_per_card l
                JOIN rfid_owner.rfid_card c ON l.card_id = c.card_id
                LEFT JOIN rfid_owner.organization o ON l.new_org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                {where}";

            var total = await _balanceRepository.ExecuteQueryAsync<int>(countSql, input);
            if (total.Count == 0 || total[0] == 0) return new PagedResultDto<InventorySnapshotReportDto>(0, new List<InventorySnapshotReportDto>());

            var dataSql = $@"
                {snapshotCte}
                SELECT
                    o.org_name AS OrgName,
                    g.goods_name AS GoodsName,
                    l.new_stock_status AS StockStatus,
                    COUNT(l.card_id)::int AS Quantity,
                    @SnapshotDate::timestamptz AS SnapshotDate
                FROM latest_per_card l
                JOIN rfid_owner.rfid_card c ON l.card_id = c.card_id
                LEFT JOIN rfid_owner.organization o ON l.new_org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                {where}
                GROUP BY o.org_name, g.goods_name, l.new_stock_status
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "o.org_name, g.goods_name" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _balanceRepository.ExecuteQueryAsync<InventorySnapshotReportDto>(dataSql, input);
            return new PagedResultDto<InventorySnapshotReportDto>(total[0], items);
        }

        // --- UC-21A: Distribution order summary (paged) ---
        public async Task<PagedResultDto<DistributionSummaryDto>> GetDistributionOrderSummaryAsync(GetDistributionSummaryInput input)
        {
            var where = @"
                WHERE (@FromOrgCode IS NULL OR fo.org_code = @FromOrgCode)
                  AND (@ToOrgCode IS NULL OR to_o.org_code = @ToOrgCode)
                  AND (@OrderType IS NULL OR o.order_type = @OrderType)
                  AND (@Status IS NULL OR o.status = @Status)
                  AND (@DateFrom::timestamptz IS NULL OR o.created_at >= @DateFrom::timestamptz)
                  AND (@DateTo::timestamptz IS NULL OR o.created_at <= @DateTo::timestamptz)";

            var countSql = $@"
                SELECT COUNT(1) FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}";

            var total = await _orderRepository.ExecuteQueryAsync<int>(countSql, input);
            if (total.Count == 0 || total[0] == 0) return new PagedResultDto<DistributionSummaryDto>(0, new List<DistributionSummaryDto>());

            var dataSql = $@"
                SELECT
                    o.order_id AS OrderId,
                    o.order_code AS OrderCode,
                    o.order_type AS OrderType,
                    o.status AS Status,
                    fo.org_name AS FromOrgName,
                    to_o.org_name AS ToOrgName,
                    o.total_quantity AS TotalSerials,
                    o.created_at AS CreatedAt,
                    o.completed_at AS CompletedAt
                FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "o.created_at DESC" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _orderRepository.ExecuteQueryAsync<DistributionSummaryDto>(dataSql, input);
            return new PagedResultDto<DistributionSummaryDto>(total[0], items);
        }
        public async Task<PagedResultDto<DistributionSummaryDto>> GetDistributionToAgencyOrderSummaryAsync(GetDistributionSummaryInput input)
        {
            var where = @"
                WHERE o.order_type = 2
                AND o.from_org_id = 1001
                AND (@FromOrgCode IS NULL OR fo.org_code = @FromOrgCode)
                AND (@ToOrgCode IS NULL OR to_o.org_code = @ToOrgCode)
                AND (@Status IS NULL OR o.status = @Status)
                AND (@DateFrom::timestamptz IS NULL OR o.created_at >= @DateFrom::timestamptz)
                AND (@DateTo::timestamptz IS NULL OR o.created_at <= @DateTo::timestamptz)";

            var countSql = $@"
                SELECT COUNT(1) FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}";

            var total = await _orderRepository.ExecuteQueryAsync<int>(countSql, input);
            if (total.Count == 0 || total[0] == 0) return new PagedResultDto<DistributionSummaryDto>(0, new List<DistributionSummaryDto>());

            var dataSql = $@"
                SELECT
                    o.order_id AS OrderId,
                    o.order_code AS OrderCode,
                    o.order_type AS OrderType,
                    o.status AS Status,
                    fo.org_name AS FromOrgName,
                    to_o.org_name AS ToOrgName,
                    o.total_quantity AS TotalSerials,
                    o.created_at AS CreatedAt,
                    o.completed_at AS CompletedAt
                FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "o.created_at DESC" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _orderRepository.ExecuteQueryAsync<DistributionSummaryDto>(dataSql, input);
            return new PagedResultDto<DistributionSummaryDto>(total[0], items);
        }

        // --- UC-21B: Distribution order drilldown ---
        public async Task<DistributionOrderDetailDto> GetDistributionOrderDetailAsync(long orderId)
        {
            var headerSql = @"
                SELECT
                    o.order_id AS OrderId,
                    o.order_code AS OrderCode,
                    o.order_type AS OrderType,
                    o.status AS Status,
                    fo.org_name AS FromOrgName,
                    to_o.org_name AS ToOrgName,
                    o.total_quantity AS TotalQuantity,
                    o.note AS Note,
                    o.created_at AS CreatedAt,
                    o.completed_at AS CompletedAt
                FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                WHERE o.order_id = @OrderId";

            var headers = await _orderRepository.ExecuteQueryAsync<DistributionOrderDetailDto>(headerSql, new { OrderId = orderId });
            var header = headers.FirstOrDefault();
            if (header == null) throw new UserFriendlyException("Order not found.");

            var serialSql = @"
                SELECT
                    ms.serial AS Serial,
                    ms.etag_number AS EtagNumber,
                    g.goods_name AS GoodsName,
                    ms.old_stock_status AS OldStockStatus,
                    ms.new_stock_status AS NewStockStatus,
                    old_o.org_name AS OldOrgName,
                    new_o.org_name AS NewOrgName,
                    ms.created_at AS CreatedAt
                FROM rfid_owner.inventory_movement m
                JOIN rfid_owner.inventory_movement_serial ms ON m.movement_id = ms.movement_id
                JOIN rfid_owner.rfid_card c ON ms.card_id = c.card_id
                JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization old_o ON ms.old_org_id = old_o.org_id
                LEFT JOIN rfid_owner.organization new_o ON ms.new_org_id = new_o.org_id
                WHERE m.order_id = @OrderId
                ORDER BY ms.serial ASC";

            var serials = await _orderRepository.ExecuteQueryAsync<DistributionSerialDetailDto>(serialSql, new { OrderId = orderId });
            header.Serials = serials.ToList();
            return header;
        }

        // --- Exports: reuse same SQL without pagination, build xlsx via MiniExcel ---
        public async Task<byte[]> ExportInventoryBalanceReportAsync(GetInventoryBalanceReportInput input)
        {
            var where = @"
                WHERE (@OrgCode IS NULL OR o.org_code = @OrgCode)
                  AND (@GoodsCode IS NULL OR g.goods_code = @GoodsCode)
                  AND (@StockStatus IS NULL OR b.stock_status = @StockStatus)
                  AND (@UpdatedAtFrom::timestamptz IS NULL OR b.updated_at >= @UpdatedAtFrom::timestamptz)
                  AND (@UpdatedAtTo::timestamptz IS NULL OR b.updated_at <= @UpdatedAtTo::timestamptz)";

            var dataSql = $@"
                SELECT
                    o.org_name AS OrgName,
                    g.goods_name AS GoodsName,
                    p.org_name AS ProviderName,
                    b.goods_status AS GoodsStatus,
                    b.stock_status AS StockStatus,
                    b.quantity AS Quantity,
                    b.available_quantity AS AvailableQuantity,
                    b.updated_at AS UpdatedAt
                FROM rfid_owner.inventory_balance b
                LEFT JOIN rfid_owner.organization o ON b.org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON b.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization p ON b.provider_org_id = p.org_id
                {where}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "b.updated_at DESC" : input.Sorting)}";

            var data = await _balanceRepository.ExecuteQueryAsync<InventoryBalanceReportDto>(dataSql, input);

            var items = new List<Dictionary<string, object>>();
            int stt = 1;
            foreach (var row in data)
            {
                items.Add(new Dictionary<string, object>()
                {
                    { L("No."), stt++ },
                    { L("OrgName"), row.OrgName },
                    { L("GoodsName"), row.GoodsName },
                    { L("ProviderName"), row.ProviderName },
                    { L("GoodsStatus"), row.GoodsStatus },
                    { L("StockStatus"), row.StockStatus },
                    { L("Quantity"), row.Quantity },
                    { L("AvailableQuantity"), row.AvailableQuantity },
                    { L("UpdatedAt"), row.UpdatedAt.ToString("dd/MM/yyyy HH:mm:ss") }
                });
            }

            using (var stream = new MemoryStream())
            {
                stream.SaveAs(items);
                return stream.ToArray();
            }
        }

        public async Task<byte[]> ExportInventorySnapshotReportAsync(GetInventorySnapshotReportInput input)
        {
            var where = @"
                WHERE (@OrgCode IS NULL OR o.org_code = @OrgCode)
                  AND (@GoodsCode IS NULL OR g.goods_code = @GoodsCode)";

            var snapshotCte = @"
                WITH latest_per_card AS (
                    SELECT DISTINCT ON (card_id)
                        card_id,
                        new_org_id,
                        new_stock_status,
                        changed_at
                    FROM rfid_owner.card_lifecycle_log
                    WHERE (@SnapshotDate::timestamptz IS NULL OR changed_at <= @SnapshotDate::timestamptz)
                    ORDER BY card_id, changed_at DESC
                )";

            var dataSql = $@"
                {snapshotCte}
                SELECT
                    o.org_name AS OrgName,
                    g.goods_name AS GoodsName,
                    l.new_stock_status AS StockStatus,
                    COUNT(l.card_id)::int AS Quantity,
                    @SnapshotDate::timestamptz AS SnapshotDate
                FROM latest_per_card l
                JOIN rfid_owner.rfid_card c ON l.card_id = c.card_id
                LEFT JOIN rfid_owner.organization o ON l.new_org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                {where}
                GROUP BY o.org_name, g.goods_name, l.new_stock_status
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "o.org_name, g.goods_name" : input.Sorting)}";

            var data = await _balanceRepository.ExecuteQueryAsync<InventorySnapshotReportDto>(dataSql, input);

            var items = new List<Dictionary<string, object>>();
            int stt = 1;
            foreach (var row in data)
            {
                items.Add(new Dictionary<string, object>()
                {
                    { L("No."), stt++ },
                    { L("OrgName"), row.OrgName },
                    { L("GoodsName"), row.GoodsName },
                    { L("StockStatus"), row.StockStatus },
                    { L("Quantity"), row.Quantity },
                    { L("SnapshotDate"), row.SnapshotDate.ToString("dd/MM/yyyy") }
                });
            }

            using (var stream = new MemoryStream())
            {
                stream.SaveAs(items);
                return stream.ToArray();
            }
        }

        public async Task<byte[]> ExportDistributionReportAsync(GetDistributionSummaryInput input)
        {
            var where = @"
                WHERE (@FromOrgCode IS NULL OR fo.org_code = @FromOrgCode)
                  AND (@ToOrgCode IS NULL OR to_o.org_code = @ToOrgCode)
                  AND (@OrderType IS NULL OR o.order_type = @OrderType)
                  AND (@Status IS NULL OR o.status = @Status)
                  AND (@DateFrom::timestamptz IS NULL OR o.created_at >= @DateFrom::timestamptz)
                  AND (@DateTo::timestamptz IS NULL OR o.created_at <= @DateTo::timestamptz)";

            var dataSql = $@"
                SELECT
                    o.order_id AS OrderId,
                    o.order_code AS OrderCode,
                    o.order_type AS OrderType,
                    o.status AS Status,
                    fo.org_name AS FromOrgName,
                    to_o.org_name AS ToOrgName,
                    o.total_quantity AS TotalSerials,
                    o.created_at AS CreatedAt,
                    o.completed_at AS CompletedAt
                FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "o.created_at DESC" : input.Sorting)}";

            var data = await _orderRepository.ExecuteQueryAsync<DistributionSummaryDto>(dataSql, input);

            var items = new List<Dictionary<string, object>>();
            int stt = 1;
            foreach (var row in data)
            {
                items.Add(new Dictionary<string, object>()
                {
                    { L("No."), stt++ },
                    { L("OrderId"), row.OrderId },
                    { L("OrderCode"), row.OrderCode },
                    { L("OrderType"), row.OrderType },
                    { L("Status"), row.Status },
                    { L("FromOrgName"), row.FromOrgName },
                    { L("ToOrgName"), row.ToOrgName },
                    { L("TotalSerials"), row.TotalSerials },
                    { L("CreatedAt"), row.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss") },
                    { L("CompletedAt"), row.CompletedAt?.ToString("dd/MM/yyyy HH:mm:ss") }
                });
            }

            using (var stream = new MemoryStream())
            {
                stream.SaveAs(items);
                return stream.ToArray();
            }
        }

        public async Task<PagedResultDto<DistributionSummaryDto>> GetRecallOrderSummaryAsync(GetDistributionSummaryInput input)
        {
            var where = @"
                WHERE o.order_type = 3
                  AND (@FromOrgCode IS NULL OR fo.org_code = @FromOrgCode)
                  AND (@ToOrgCode IS NULL OR to_o.org_code = @ToOrgCode)
                  AND (@Status IS NULL OR o.status = @Status)
                  AND (@DateFrom::timestamptz IS NULL OR o.created_at >= @DateFrom::timestamptz)
                  AND (@DateTo::timestamptz IS NULL OR o.created_at <= @DateTo::timestamptz)";

            var countSql = $@"
                SELECT COUNT(1) FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}";

            var total = await _orderRepository.ExecuteQueryAsync<int>(countSql, input);
            if (total.Count == 0 || total[0] == 0)
                return new PagedResultDto<DistributionSummaryDto>(0, new List<DistributionSummaryDto>());

            var dataSql = $@"
                SELECT
                    o.order_id AS OrderId,
                    o.order_code AS OrderCode,
                    o.order_type AS OrderType,
                    o.status AS Status,
                    fo.org_name AS FromOrgName,
                    to_o.org_name AS ToOrgName,
                    o.total_quantity AS TotalSerials,
                    o.created_at AS CreatedAt,
                    o.completed_at AS CompletedAt
                FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "o.created_at DESC" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _orderRepository.ExecuteQueryAsync<DistributionSummaryDto>(dataSql, input);
            return new PagedResultDto<DistributionSummaryDto>(total[0], items);
        }

        public async Task<byte[]> ExportRecallReportAsync(GetDistributionSummaryInput input)
        {
            var where = @"
                WHERE o.order_type = 3
                  AND (@FromOrgCode IS NULL OR fo.org_code = @FromOrgCode)
                  AND (@ToOrgCode IS NULL OR to_o.org_code = @ToOrgCode)
                  AND (@Status IS NULL OR o.status = @Status)
                  AND (@DateFrom::timestamptz IS NULL OR o.created_at >= @DateFrom::timestamptz)
                  AND (@DateTo::timestamptz IS NULL OR o.created_at <= @DateTo::timestamptz)";

            var dataSql = $@"
                SELECT
                    o.order_id AS OrderId,
                    o.order_code AS OrderCode,
                    o.order_type AS OrderType,
                    o.status AS Status,
                    fo.org_name AS FromOrgName,
                    to_o.org_name AS ToOrgName,
                    o.total_quantity AS TotalSerials,
                    o.created_at AS CreatedAt,
                    o.completed_at AS CompletedAt
                FROM rfid_owner.inventory_order o
                LEFT JOIN rfid_owner.organization fo ON o.from_org_id = fo.org_id
                LEFT JOIN rfid_owner.organization to_o ON o.to_org_id = to_o.org_id
                {where}
                ORDER BY o.created_at DESC";

            var data = await _orderRepository.ExecuteQueryAsync<DistributionSummaryDto>(dataSql, input);

            var items = new List<Dictionary<string, object>>();
            int stt = 1;
            foreach (var row in data)
            {
                items.Add(new Dictionary<string, object>
                {
                    { L("No."), stt++ },
                    { L("OrderCode"), row.OrderCode },
                    { L("OrderType"), row.OrderType },
                    { L("Status"), row.Status },
                    { L("FromOrgName"), row.FromOrgName },
                    { L("ToOrgName"), row.ToOrgName },
                    { L("TotalSerials"), row.TotalSerials },
                    { L("CreatedAt"), row.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss") },
                    { L("CompletedAt"), row.CompletedAt?.ToString("dd/MM/yyyy HH:mm:ss") }
                });
            }

            using (var stream = new MemoryStream())
            {
                stream.SaveAs(items);
                return stream.ToArray();
            }
        }
    }
}
