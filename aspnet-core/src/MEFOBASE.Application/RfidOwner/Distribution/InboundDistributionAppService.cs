using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using ClosedXML.Excel;
using Dapper;
using Abp.Application.Services.Dto;
using Abp.UI;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner;
using MEFOBASE.RfidOwner.Distribution.Dto;

namespace MEFOBASE.RfidOwner.Distribution
{
    public class InboundDistributionAppService : MEFOBASEAppServiceBase, IInboundDistributionAppService
    {
        private readonly IRfidRepositoryBase<RfidCard> _rfidRepository;
        private static bool _dbSeeded = false;

        public InboundDistributionAppService(IRfidRepositoryBase<RfidCard> rfidRepository)
        {
            _rfidRepository = rfidRepository;
        }

        public async Task<PagedResultDto<CardDistributionListDto>> GetAvailableCardsForDistribution(GetAvailableCardsInput input)
        {
            var sqlParams = new
            {
                SerialFrom = string.IsNullOrEmpty(input.SerialFrom) ? null : input.SerialFrom,
                SerialTo = string.IsNullOrEmpty(input.SerialTo) ? null : input.SerialTo,
                Etag = string.IsNullOrEmpty(input.EtagNumber) ? null : $"%{input.EtagNumber}%",
                input.GoodsId,
                input.BatchId,
                input.SkipCount,
                input.MaxResultCount
            };

            string baseWhereClause = @"
                WHERE c.stock_status = 1 
                  AND c.current_org_id IS NULL
                  AND (@SerialFrom IS NULL OR c.serial >= @SerialFrom)
                  AND (@SerialTo IS NULL OR c.serial <= @SerialTo)
                  AND (@Etag IS NULL OR c.etag_number ILIKE @Etag)
                  AND (@GoodsId IS NULL OR c.goods_id = @GoodsId)
                  AND (@BatchId IS NULL OR c.batch_id = @BatchId)";

            string countSql = $@"SELECT COUNT(1) FROM rfid_owner.rfid_card c {baseWhereClause}";

            string dataSql = $@"
                SELECT 
                    c.card_id as CardId,
                    c.serial as Serial,
                    c.etag_number as EtagNumber,
                    g.goods_code as GoodsCode,
                    g.goods_name as GoodsName,
                    b.batch_code as BatchCode,
                    c.instock_at as ImportDate
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                LEFT JOIN rfid_owner.provider_serial_batch b ON c.batch_id = b.batch_id
                {baseWhereClause}
                ORDER BY c.serial ASC
                OFFSET @SkipCount LIMIT @MaxResultCount";

            var totalCountList = await _rfidRepository.ExecuteQueryAsync<long>(countSql, sqlParams);
            long totalCount = totalCountList.FirstOrDefault();

            var items = await _rfidRepository.ExecuteQueryAsync<CardDistributionListDto>(dataSql, sqlParams);

            return new PagedResultDto<CardDistributionListDto>((int)totalCount, items);
        }

        public async Task<PagedResultDto<DistributionOrderForRecallDto>> GetDistributionOrdersByAgencyAsync(GetDistributionOrdersByAgencyInput input)
        {
            if (!_dbSeeded)
            {
                try
                {
                    await _rfidRepository.ExecuteSqlCommandAsync(@"
                        INSERT INTO rfid_owner.domain_value (domain_id, domain_type, code, name, sort_order, is_active)
                        VALUES (nextval('rfid_owner.domain_value_id_seq'), 'STOCK_STATUS', '9', 'Đã thu hồi', 9, true)
                        ON CONFLICT DO NOTHING;");
                    _dbSeeded = true;
                }
                catch (Exception)
                {
                    // Ignore
                }
            }

            var sqlParams = new
            {
                input.AgencyId,
                input.SkipCount,
                input.MaxResultCount
            };

            string countSql = @"
                SELECT COUNT(1) FROM rfid_owner.inventory_order
                WHERE to_org_id = @AgencyId AND order_type = 2 AND status = 5";

            string dataSql = @"
                SELECT 
                    order_id   AS OrderId,
                    order_code AS OrderCode,
                    total_quantity AS TotalQuantity,
                    created_at AS CreatedAt,
                    note       AS Note
                FROM rfid_owner.inventory_order
                WHERE to_org_id = @AgencyId AND order_type = 2 AND status = 5
                ORDER BY created_at DESC
                OFFSET @SkipCount LIMIT @MaxResultCount";

            var totalCountList = await _rfidRepository.ExecuteQueryAsync<long>(countSql, sqlParams);
            long totalCount = totalCountList.FirstOrDefault();
            var items = await _rfidRepository.ExecuteQueryAsync<DistributionOrderForRecallDto>(dataSql, sqlParams);
            return new PagedResultDto<DistributionOrderForRecallDto>((int)totalCount, items);
        }

        public async Task<PagedResultDto<CardRecallListDto>> GetAssignedCardsForRecall(GetAssignedCardsInput input)
        {
            var sqlParams = new
            {
                input.TargetAgencyId,
                input.OrderId,
                Serial = string.IsNullOrEmpty(input.Serial) ? null : $"%{input.Serial}%",
                Etag = string.IsNullOrEmpty(input.EtagNumber) ? null : $"%{input.EtagNumber}%",
                input.SkipCount,
                input.MaxResultCount
            };

            // When OrderId is provided, try to match via movement serial join first.
            // If that yields 0, fall back to all cards at the agency (handles seed/legacy data).
            string baseJoin = @"
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization o ON c.current_org_id = o.org_id";

            string baseWhere = @"
                WHERE c.stock_status = 3
                  AND c.current_org_id = @TargetAgencyId
                  AND (@Serial IS NULL OR c.serial ILIKE @Serial)
                  AND (@Etag IS NULL OR c.etag_number ILIKE @Etag)";

            string orderFilter = @"
                  AND (@OrderId IS NULL OR c.card_id IN (
                      SELECT ims.card_id
                      FROM rfid_owner.inventory_movement_serial ims
                      JOIN rfid_owner.inventory_movement im ON im.movement_id = ims.movement_id
                      WHERE im.order_id = @OrderId
                  ))";

            string countSql = $"SELECT COUNT(1) {baseJoin} {baseWhere} {orderFilter}";
            string dataSql = $@"
                SELECT
                    c.card_id     AS CardId,
                    c.serial      AS Serial,
                    c.etag_number AS EtagNumber,
                    g.goods_code  AS GoodsCode,
                    o.org_code    AS AgencyCode,
                    o.org_name    AS AgencyName,
                    c.updated_at  AS UpdatedAt
                {baseJoin} {baseWhere} {orderFilter}
                ORDER BY c.updated_at DESC
                OFFSET @SkipCount LIMIT @MaxResultCount";

            var totalCountList = await _rfidRepository.ExecuteQueryAsync<long>(countSql, sqlParams);
            long totalCount = totalCountList.FirstOrDefault();

            // Fallback: if OrderId was given but no movement serial records exist (legacy/seed data),
            // return all cards at the agency so the screen is never empty unexpectedly.
            if (totalCount == 0 && input.OrderId.HasValue)
            {
                string fallbackCount = $"SELECT COUNT(1) {baseJoin} {baseWhere}";
                string fallbackData = $@"
                    SELECT
                        c.card_id     AS CardId,
                        c.serial      AS Serial,
                        c.etag_number AS EtagNumber,
                        g.goods_code  AS GoodsCode,
                        o.org_code    AS AgencyCode,
                        o.org_name    AS AgencyName,
                        c.updated_at  AS UpdatedAt
                    {baseJoin} {baseWhere}
                    ORDER BY c.updated_at DESC
                    OFFSET @SkipCount LIMIT @MaxResultCount";

                totalCountList = await _rfidRepository.ExecuteQueryAsync<long>(fallbackCount, sqlParams);
                totalCount = totalCountList.FirstOrDefault();
                var fallbackItems = await _rfidRepository.ExecuteQueryAsync<CardRecallListDto>(fallbackData, sqlParams);
                return new PagedResultDto<CardRecallListDto>((int)totalCount, fallbackItems);
            }

            var items = await _rfidRepository.ExecuteQueryAsync<CardRecallListDto>(dataSql, sqlParams);
            return new PagedResultDto<CardRecallListDto>((int)totalCount, items);
        }

        public async Task<byte[]> PreviewRecallAsync(PreviewRecallInput input)
        {
            var cards = await _rfidRepository.ExecuteQueryAsync<dynamic>(@"
                SELECT c.serial, c.etag_number, g.goods_name, o.org_name AS agency_name
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization o ON c.current_org_id = o.org_id
                WHERE c.card_id = ANY(@CardIds)",
                new { input.CardIds });

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Xem trước thu hồi");
            ws.Cell(1, 1).Value = "Serial";
            ws.Cell(1, 2).Value = "Số ETag";
            ws.Cell(1, 3).Value = "Loại hàng";
            ws.Cell(1, 4).Value = "Đại lý";

            int row = 2;
            foreach (var c in cards)
            {
                ws.Cell(row, 1).Value = (string)c.serial;
                ws.Cell(row, 2).Value = (string)c.etag_number;
                ws.Cell(row, 3).Value = (string)c.goods_name;
                ws.Cell(row, 4).Value = (string)c.agency_name;
                row++;
            }

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<byte[]> PreviewDistributionAsync(PreviewDistributionInput input)
        {
            if (input.CardIds == null || input.CardIds.Length == 0)
                throw new UserFriendlyException("Please select at least one RFID card.");

            var rows = await _rfidRepository.ExecuteQueryAsync<DistributedCardReceiptRow>(@"
                SELECT
                    c.serial        AS Serial,
                    c.etag_number   AS EtagNumber,
                    g.goods_name    AS GoodsName,
                    c.instock_at    AS DistributedAt,
                    c.expiry_date   AS ExpiryDate
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                WHERE c.card_id = ANY(@CardIds)
                  AND c.stock_status = 1
                  AND c.current_org_id IS NULL
                ORDER BY c.serial ASC",
                new { input.CardIds });

            if (rows.Count != input.CardIds.Length)
                throw new UserFriendlyException("Some selected cards are no longer available. Please refresh and try again.");

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Xem trước phân phối");

            ws.Cell("A1").Value = "XEM TRƯỚC DANH SÁCH THẺ PHÂN PHỐI";
            ws.Range("A1:E1").Merge().Style
                .Font.SetBold(true)
                .Font.SetFontSize(13)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A2").Value = $"Tổng số thẻ: {rows.Count}";
            ws.Cell("A3").Value = $"Thời gian xem trước: {DateTime.Now:dd/MM/yyyy HH:mm}";

            int headerRow = 5;
            ws.Cell(headerRow, 1).Value = "STT";
            ws.Cell(headerRow, 2).Value = "Serial";
            ws.Cell(headerRow, 3).Value = "Etag Number";
            ws.Cell(headerRow, 4).Value = "Loại thẻ";
            ws.Cell(headerRow, 5).Value = "Ngày hết hạn";

            ws.Range(headerRow, 1, headerRow, 5).Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#1F3864"))
                .Font.SetFontColor(XLColor.White)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                int r = headerRow + 1 + i;
                ws.Cell(r, 1).Value = i + 1;
                ws.Cell(r, 2).Value = row.Serial;
                ws.Cell(r, 3).Value = row.EtagNumber;
                ws.Cell(r, 4).Value = row.GoodsName;
                ws.Cell(r, 5).Value = row.ExpiryDate?.ToString("dd/MM/yyyy") ?? "";
                if (i % 2 == 1)
                    ws.Range(r, 1, r, 5).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F2F2F2"));
            }

            ws.Columns(1, 5).AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> DistributeCardsAsync(DistributeCardsInput input)
        {
            if (input.CardIds == null || input.CardIds.Length == 0)
                throw new UserFriendlyException("Please select at least one RFID card to distribute.");

            long currentStaffId = AbpSession.UserId ?? 0;

            var verifiedIds = await _rfidRepository.ExecuteQueryAsync<long>(@"
                SELECT card_id FROM rfid_owner.rfid_card
                WHERE card_id = ANY(@CardIds)
                  AND stock_status = 1
                  AND current_org_id IS NULL",
                new { input.CardIds });

            if (verifiedIds.Count != input.CardIds.Length)
                throw new UserFriendlyException(
                    "Some selected cards are no longer available in the central warehouse. Please refresh and try again.");

            await _rfidRepository.ExecuteSqlCommandAsync(@"
                UPDATE rfid_owner.rfid_card
                SET stock_status   = 3,
                    current_org_id = @AgencyId,
                    outstock_at    = NOW(),
                    updated_at     = NOW()
                WHERE card_id = ANY(@CardIds)",
                new { AgencyId = input.TargetAgencyId, input.CardIds });

            // Create inventory order
            var orderId = (await _rfidRepository.ExecuteQueryAsync<long>(@"
                INSERT INTO rfid_owner.inventory_order (
                    order_id, order_code, order_type, status,
                    from_org_id, to_org_id, total_quantity,
                    created_by, completed_by, note, created_at, completed_at, updated_at
                ) VALUES (
                    nextval('rfid_owner.inventory_order_id_seq'),
                    'PP-' || TO_CHAR(NOW(), 'YYYYMMDD') || '-' || LPAD(nextval('rfid_owner.inventory_order_id_seq')::text, 4, '0'),
                    2, 5,
                    1001, @AgencyId, @TotalQuantity,
                    @StaffId, @StaffId, @Note, NOW(), NOW(), NOW()
                ) RETURNING order_id",
                new { AgencyId = input.TargetAgencyId, TotalQuantity = input.CardIds.Length, StaffId = currentStaffId, input.Note }
            )).FirstOrDefault();

            // Create inventory movement
            var movementId = (await _rfidRepository.ExecuteQueryAsync<long>(@"
                INSERT INTO rfid_owner.inventory_movement (
                    movement_id, movement_code, order_id, movement_type, status,
                    from_org_id, to_org_id, export_staff_id, note,
                    started_at, completed_at, created_at, updated_at
                ) VALUES (
                    nextval('rfid_owner.inventory_movement_id_seq'),
                    'XK-' || TO_CHAR(NOW(), 'YYYYMMDD') || '-' || LPAD(nextval('rfid_owner.inventory_movement_id_seq')::text, 4, '0'),
                    @OrderId, 2, 2,
                    1001, @AgencyId, @StaffId, @Note,
                    NOW(), NOW(), NOW(), NOW()
                ) RETURNING movement_id",
                new { OrderId = orderId, AgencyId = input.TargetAgencyId, StaffId = currentStaffId, input.Note }
            )).FirstOrDefault();

            // Create inventory movement serials
            await _rfidRepository.ExecuteSqlCommandAsync(@"
                INSERT INTO rfid_owner.inventory_movement_serial (
                    movement_id, card_id, serial, etag_number,
                    old_org_id, new_org_id,
                    old_goods_status, new_goods_status,
                    old_stock_status, new_stock_status,
                    created_at
                )
                SELECT
                    @MovementId, card_id, serial, etag_number,
                    NULL, @AgencyId,
                    1, 1,
                    1, 3,
                    NOW()
                FROM rfid_owner.rfid_card
                WHERE card_id = ANY(@CardIds)",
                new { MovementId = movementId, AgencyId = input.TargetAgencyId, input.CardIds });

            await _rfidRepository.ExecuteSqlCommandAsync(@"
                INSERT INTO rfid_owner.card_lifecycle_log (
                    log_id, card_id, serial, etag_number,
                    old_org_id, new_org_id,
                    old_goods_status, new_goods_status,
                    old_stock_status, new_stock_status,
                    changed_by, note, changed_at
                )
                SELECT
                    nextval('rfid_owner.card_lifecycle_log_id_seq'),
                    card_id, serial, etag_number,
                    NULL, @AgencyId,
                    1, 1,
                    1, 3,
                    @StaffId, @Note, NOW()
                FROM rfid_owner.rfid_card
                WHERE card_id = ANY(@CardIds)",
                new { AgencyId = input.TargetAgencyId, StaffId = currentStaffId, input.Note, input.CardIds });

            await _rfidRepository.ExecuteSqlCommandAsync(@"
                UPDATE rfid_owner.inventory_balance ib
                SET quantity           = ib.quantity - grp.cnt,
                    available_quantity = ib.available_quantity - grp.cnt,
                    updated_at         = NOW()
                FROM (
                    SELECT goods_id, provider_org_id, COUNT(1)::int AS cnt
                    FROM rfid_owner.rfid_card
                    WHERE card_id = ANY(@CardIds)
                    GROUP BY goods_id, provider_org_id
                ) grp
                WHERE ib.org_id IS NULL
                  AND ib.goods_id        = grp.goods_id
                  AND ib.provider_org_id = grp.provider_org_id
                  AND ib.stock_status    = 1",
                new { input.CardIds });

            await _rfidRepository.ExecuteSqlCommandAsync(@"
                INSERT INTO rfid_owner.inventory_balance
                    (balance_id, org_id, goods_id, provider_org_id, goods_status, stock_status, quantity, available_quantity, updated_at)
                SELECT
                    nextval('rfid_owner.inventory_balance_id_seq'),
                    @AgencyId, goods_id, provider_org_id, 1, 3, COUNT(1)::int, 0, NOW()
                FROM rfid_owner.rfid_card
                WHERE card_id = ANY(@CardIds)
                GROUP BY goods_id, provider_org_id
                ON CONFLICT (org_id, goods_id, provider_org_id, goods_status, stock_status)
                DO UPDATE SET
                    quantity   = rfid_owner.inventory_balance.quantity + EXCLUDED.quantity,
                    updated_at = NOW()",
                new { AgencyId = input.TargetAgencyId, input.CardIds });

            var receiptRows = await _rfidRepository.ExecuteQueryAsync<DistributedCardReceiptRow>(@"
                SELECT
                    c.serial        AS Serial,
                    c.etag_number   AS EtagNumber,
                    g.goods_name    AS GoodsName,
                    c.outstock_at   AS DistributedAt,
                    c.expiry_date   AS ExpiryDate
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                WHERE c.card_id = ANY(@CardIds)
                ORDER BY c.serial ASC",
                new { input.CardIds });

            var agencyName = (await _rfidRepository.ExecuteQueryAsync<string>(@"
                SELECT org_name FROM rfid_owner.organization WHERE org_id = @AgencyId",
                new { AgencyId = input.TargetAgencyId })).FirstOrDefault() ?? input.TargetAgencyId.ToString();

            var orderCode = (await _rfidRepository.ExecuteQueryAsync<string>(@"
                SELECT order_code FROM rfid_owner.inventory_order WHERE order_id = @OrderId",
                new { OrderId = orderId })).FirstOrDefault() ?? string.Empty;

            return BuildDistributionReceiptExcel(receiptRows.ToList(), agencyName, input.Note, orderCode);
        }

        private byte[] BuildDistributionReceiptExcel(
            List<DistributedCardReceiptRow> rows,
            string agencyName,
            string note,
            string orderCode)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Biên bản phân phối");

            ws.Cell("A1").Value = "BIÊN BẢN PHÂN PHỐI THẺ RFID";
            ws.Range("A1:F1").Merge().Style
                .Font.SetBold(true)
                .Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A2").Value = $"Số phiếu: {orderCode}";
            ws.Cell("A3").Value = $"Đại lý nhận: {agencyName}";
            ws.Cell("A4").Value = $"Ngày phân phối: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws.Cell("A5").Value = $"Ghi chú: {note}";
            ws.Cell("A6").Value = $"Tổng số thẻ: {rows.Count}";

            int headerRow = 8;
            ws.Cell(headerRow, 1).Value = "STT";
            ws.Cell(headerRow, 2).Value = "Serial";
            ws.Cell(headerRow, 3).Value = "Etag Number";
            ws.Cell(headerRow, 4).Value = "Loại thẻ";
            ws.Cell(headerRow, 5).Value = "Ngày phân phối";
            ws.Cell(headerRow, 6).Value = "Ngày hết hạn";

            ws.Range(headerRow, 1, headerRow, 6).Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#1F3864"))
                .Font.SetFontColor(XLColor.White)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                int r = headerRow + 1 + i;
                ws.Cell(r, 1).Value = i + 1;
                ws.Cell(r, 2).Value = row.Serial;
                ws.Cell(r, 3).Value = row.EtagNumber;
                ws.Cell(r, 4).Value = row.GoodsName;
                ws.Cell(r, 5).Value = row.DistributedAt?.ToString("dd/MM/yyyy HH:mm") ?? "";
                ws.Cell(r, 6).Value = row.ExpiryDate?.ToString("dd/MM/yyyy") ?? "";

                if (i % 2 == 1)
                    ws.Range(r, 1, r, 6).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F2F2F2"));
            }

            ws.Columns(1, 6).AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> RecallCardsAsync(RecallCardsInput input)
        {
            if (input.CardIds == null || input.CardIds.Length == 0)
                throw new UserFriendlyException("Please select at least one RFID card to recall.");

            var verificationSql = @"
        SELECT card_id FROM rfid_owner.rfid_card
        WHERE card_id = ANY(@CardIds) AND stock_status = 3 AND current_org_id IS NOT NULL";

            var validCards = await _rfidRepository.ExecuteQueryAsync<long>(verificationSql, new { input.CardIds });
            if (validCards.Count != input.CardIds.Length)
                throw new UserFriendlyException("Some of the selected cards are not currently assigned to an agency.");

            long currentStaffId = AbpSession.UserId ?? 0;

            // Insert recall inventory_order
            var orderCode = $"THU-{DateTime.Now:yyyyMMddHHmmss}";

            var orderRow = (await _rfidRepository.ExecuteQueryAsync<dynamic>(@"
        INSERT INTO rfid_owner.inventory_order
            (order_id, order_code, order_type, from_org_id, to_org_id, total_quantity, status, note, created_by, created_at)
        SELECT
            nextval('rfid_owner.inventory_order_id_seq'),
            @OrderCode, 3, c.current_org_id, NULL, @Quantity, 5, @Note, @CreatedBy, NOW()
        FROM rfid_owner.rfid_card c
        WHERE c.card_id = @FirstCardId
        RETURNING order_id",
                new
                {
                    OrderCode = orderCode,
                    Quantity = input.CardIds.Length,
                    input.Note,
                    CreatedBy = currentStaffId,
                    FirstCardId = input.CardIds[0]
                })).FirstOrDefault();

            long recallOrderId = (long)orderRow.order_id;

            var fromOrgId = (await _rfidRepository.ExecuteQueryAsync<long>(
                "SELECT current_org_id FROM rfid_owner.rfid_card WHERE card_id = @id",
                new { id = input.CardIds[0] })).FirstOrDefault();

            long movementId = (await _rfidRepository.ExecuteQueryAsync<long>(@"
        INSERT INTO rfid_owner.inventory_movement
            (movement_id, movement_code, order_id, movement_type, status, from_org_id, to_org_id, export_staff_id, note, started_at, completed_at, created_at, updated_at)
        VALUES
            (nextval('rfid_owner.inventory_movement_id_seq'), @MovementCode, @OrderId, 3, 2, @FromOrgId, NULL, @StaffId, @Note, NOW(), NOW(), NOW(), NOW())
        RETURNING movement_id",
                new
                {
                    MovementCode = $"MOV-RECALL-{DateTime.Now:yyyyMMddHHmmss}",
                    OrderId = recallOrderId,
                    FromOrgId = fromOrgId,
                    StaffId = currentStaffId,
                    input.Note
                }
            )).FirstOrDefault();

            // Collect receipt data before writes — avoids two-connection visibility problem
            var receiptRows = new List<(string Serial, string EtagNumber, string GoodsName, string AgencyName)>();

            foreach (var cardId in input.CardIds)
            {
                var cardDetails = (await _rfidRepository.ExecuteQueryAsync<dynamic>(@"
            SELECT goods_id, provider_org_id, current_org_id, etag_number, serial
            FROM rfid_owner.rfid_card WHERE card_id = @cardId",
                    new { cardId })).FirstOrDefault();

                var p = new
                {
                    cardId,
                    OldAgencyId = (long)cardDetails.current_org_id,
                    currentStaffId,
                    input.Note,
                    GoodsId = (long)cardDetails.goods_id,
                    ProviderOrgId = (long)cardDetails.provider_org_id,
                    EtagNumber = (string)cardDetails.etag_number,
                    Serial = (string)cardDetails.serial,
                    movementId,
                    recallOrderId
                };

                // Collect names for receipt before any writes
                var names = (await _rfidRepository.ExecuteQueryAsync<dynamic>(@"
            SELECT g.goods_name, o.org_name AS agency_name
            FROM rfid_owner.goods g, rfid_owner.organization o
            WHERE g.goods_id = @GoodsId AND o.org_id = @OldAgencyId",
                    new { p.GoodsId, p.OldAgencyId })).FirstOrDefault();

                receiptRows.Add((
                    p.Serial,
                    p.EtagNumber,
                    (string)(names?.goods_name ?? ""),
                    (string)(names?.agency_name ?? "")
                ));

                // Update card: status=9, clear org
                await _rfidRepository.ExecuteSqlCommandAsync(@"
            UPDATE rfid_owner.rfid_card
            SET stock_status = 9, current_org_id = NULL, updated_at = NOW()
            WHERE card_id = @cardId", p);

                // Insert movement serial
                await _rfidRepository.ExecuteSqlCommandAsync(@"
            INSERT INTO rfid_owner.inventory_movement_serial
                (movement_serial_id, movement_id, card_id, serial, etag_number)
            VALUES
                (nextval('rfid_owner.inventory_movement_serial_id_seq'), @movementId, @cardId, @Serial, @EtagNumber)", p);

                // Lifecycle log
                await _rfidRepository.ExecuteSqlCommandAsync(@"
            INSERT INTO rfid_owner.card_lifecycle_log
                (log_id, card_id, serial, etag_number,
                 old_org_id, new_org_id, old_goods_status, new_goods_status, old_stock_status, new_stock_status,
                 changed_by, note, changed_at)
            VALUES
                (nextval('rfid_owner.card_lifecycle_log_id_seq'), @cardId, @Serial, @EtagNumber,
                 @OldAgencyId, NULL, 1, 1, 3, 9,
                 @currentStaffId, @Note, NOW())", p);

                // Decrement agency balance (stock_status=3)
                await _rfidRepository.ExecuteSqlCommandAsync(@"
            UPDATE rfid_owner.inventory_balance
            SET quantity = quantity - 1, updated_at = NOW()
            WHERE org_id = @OldAgencyId AND goods_id = @GoodsId AND provider_org_id = @ProviderOrgId AND stock_status = 3", p);

                // Increment central warehouse balance (stock_status=9, org_id=NULL)
                await _rfidRepository.ExecuteSqlCommandAsync(@"
            INSERT INTO rfid_owner.inventory_balance
                (balance_id, org_id, goods_id, provider_org_id, goods_status, stock_status, quantity, available_quantity, updated_at)
            VALUES
                (nextval('rfid_owner.inventory_balance_id_seq'), NULL, @GoodsId, @ProviderOrgId, 1, 9, 1, 1, NOW())
            ON CONFLICT (org_id, goods_id, provider_org_id, goods_status, stock_status)
            DO UPDATE SET quantity = rfid_owner.inventory_balance.quantity + 1,
                          available_quantity = rfid_owner.inventory_balance.available_quantity + 1,
                          updated_at = NOW()", p);
            }

            // Build receipt Excel from in-memory collected data
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Biên bản thu hồi");
            ws.Cell(1, 1).Value = "Mã phiếu thu hồi";
            ws.Cell(1, 2).Value = orderCode;
            ws.Cell(3, 1).Value = "Serial";
            ws.Cell(3, 2).Value = "Số ETag";
            ws.Cell(3, 3).Value = "Loại hàng";
            ws.Cell(3, 4).Value = "Đại lý";

            int row = 4;
            foreach (var r in receiptRows)
            {
                ws.Cell(row, 1).Value = r.Serial;
                ws.Cell(row, 2).Value = r.EtagNumber;
                ws.Cell(row, 3).Value = r.GoodsName;
                ws.Cell(row, 4).Value = r.AgencyName;
                row++;
            }

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<long[]> GetAvailableCardIdsAsync(GetAvailableCardIdsInput input)
        {
            var sqlParams = new
            {
                SerialFrom = string.IsNullOrEmpty(input.SerialFrom) ? null : input.SerialFrom,
                SerialTo = string.IsNullOrEmpty(input.SerialTo) ? null : input.SerialTo,
                input.GoodsId,
                input.BatchId,
                input.Quantity
            };

            string sql = @"
                SELECT c.card_id
                FROM rfid_owner.rfid_card c
                WHERE c.stock_status = 1
                  AND c.current_org_id IS NULL
                  AND (@SerialFrom IS NULL OR c.serial >= @SerialFrom)
                  AND (@SerialTo IS NULL OR c.serial <= @SerialTo)
                  AND (@GoodsId IS NULL OR c.goods_id = @GoodsId)
                  AND (@BatchId IS NULL OR c.batch_id = @BatchId)
                ORDER BY c.serial ASC
                LIMIT @Quantity";

            var ids = await _rfidRepository.ExecuteQueryAsync<long>(sql, sqlParams);
            return ids.ToArray();
        }
    }

    internal class DistributedCardReceiptRow
    {
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string GoodsName { get; set; }
        public DateTime? DistributedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
