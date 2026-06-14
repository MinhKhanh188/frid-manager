using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Abp.Application.Services.Dto;
using Abp.Linq.Extensions;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner;
using MEFOBASE.RfidOwner.Batches.Dto;
using System.Collections.Generic;
using Abp.EntityFrameworkCore;
using MEFOBASE.EntityFrameworkCore;
using MEFOBASE.Storage;
using Dapper;

namespace MEFOBASE.RfidOwner.Batches
{
    public class ProviderSerialBatchesAppService : MEFOBASEAppServiceBase, IProviderSerialBatchesAppService
    {
        private readonly IRfidRepositoryBase<ProviderSerialBatch> _batchRepository;
        private readonly IRfidRepositoryBase<Organization> _orgRepository;
        private readonly IRfidRepositoryBase<Goods> _goodsRepository;
        private readonly IRfidRepositoryBase<Staff> _staffRepository;
        private readonly IRfidRepositoryBase<ProviderSerialConfig> _configRepository;
        private readonly InvalidBatchRowExporter _invalidRowExporter;
        private readonly IDbContextProvider<RfidDbContext> _dbContextProvider;
        private readonly IRfidRepositoryBase<RfidCard> _cardRepository;

        public ProviderSerialBatchesAppService(
            IRfidRepositoryBase<ProviderSerialBatch> batchRepository,
            IRfidRepositoryBase<Organization> orgRepository,
            IRfidRepositoryBase<Goods> goodsRepository,
            IRfidRepositoryBase<Staff> staffRepository,
            IRfidRepositoryBase<ProviderSerialConfig> configRepository,
            InvalidBatchRowExporter invalidRowExporter,
            IDbContextProvider<RfidDbContext> dbContextProvider,
            IRfidRepositoryBase<RfidCard> cardRepository)
        {
            _batchRepository = batchRepository;
            _orgRepository = orgRepository;
            _goodsRepository = goodsRepository;
            _staffRepository = staffRepository;
            _configRepository = configRepository;
            _invalidRowExporter = invalidRowExporter;
            _dbContextProvider = dbContextProvider;
            _cardRepository = cardRepository;
        }

        public async Task<PagedResultDto<ProviderSerialBatchListDto>> GetPagedBatches(GetProviderSerialBatchesInput input)
        {
            var batchQuery = _batchRepository.GetAll();
            var orgQuery = _orgRepository.GetAll();
            var goodsQuery = _goodsRepository.GetAll();
            var staffQuery = _staffRepository.GetAll();

            var query = from b in batchQuery
                        join o in orgQuery on b.ProviderOrgId equals o.Id into orgJoined
                        from org in orgJoined.DefaultIfEmpty()
                        join g in goodsQuery on b.GoodsId equals g.Id into goodsJoined
                        from gds in goodsJoined.DefaultIfEmpty()
                        join s in staffQuery on b.CreatedBy equals s.Id into staffJoined
                        from stf in staffJoined.DefaultIfEmpty()
                        select new ProviderSerialBatchListDto
                        {
                            Id = b.Id,
                            BatchCode = b.BatchCode,
                            ProviderOrgId = b.ProviderOrgId,
                            ProviderName = org != null ? org.OrgName : string.Empty,
                            GoodsId = b.GoodsId,
                            GoodsName = gds != null ? gds.GoodsName : string.Empty,
                            SerialFrom = b.SerialFrom,
                            SerialTo = b.SerialTo,
                            TotalQuantity = b.TotalQuantity,
                            Status = b.Status,
                            Note = b.Note,
                            CreatedByStaffName = stf != null ? stf.StaffName : string.Empty,
                            CreatedAt = b.CreatedAt
                        };

            query = query
                .WhereIf(input.ProviderOrgId.HasValue, x => x.ProviderOrgId == input.ProviderOrgId.Value)
                .WhereIf(input.GoodsId.HasValue, x => x.GoodsId == input.GoodsId.Value)
                .WhereIf(input.Status.HasValue, x => x.Status == input.Status.Value)
                .WhereIf(input.FromDate.HasValue, x => x.CreatedAt >= input.FromDate.Value)
                .WhereIf(input.ToDate.HasValue, x => x.CreatedAt <= input.ToDate.Value)
                .WhereIf(!string.IsNullOrWhiteSpace(input.BatchCode), x => x.BatchCode.Contains(input.BatchCode));

            var totalCount = await query.CountAsync();

            string sortingString = string.IsNullOrWhiteSpace(input.Sorting) ? "CreatedAt desc" : input.Sorting;
            var items = await query
                .OrderBy(sortingString)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<ProviderSerialBatchListDto>(totalCount, items);
        }

        public async Task<List<ProviderSerialConfigDto>> GetProviderSerialRangesAsync(long providerOrgId)
        {
            var configs = await _configRepository.GetAll()
                .Where(c => c.ProviderOrgId == providerOrgId && c.Status == 1)
                .ToListAsync();

            return configs.Select(c => new ProviderSerialConfigDto
            {
                Id            = c.Id,
                ProviderOrgId = c.ProviderOrgId,
                GoodsId       = c.GoodsId,
                SerialFrom    = c.SerialFrom,
                SerialTo      = c.SerialTo,
                Note          = c.Note
            }).ToList();
        }

        public async Task<ImportBatchResultDto> ImportBatchFromExcelAsync(long providerOrgId, long goodsId, long serialRangeId, DateTime expiryDate, byte[] fileBytes, long createdByStaffId)
        {
            var rows = new BatchImportExcelReader().GetRowsFromExcel(fileBytes);
            if (rows == null || rows.Count == 0)
                return new ImportBatchResultDto 
                { 
                    Success = false, 
                    TotalRows = 0, 
                    ErrorCount = 0,
                    ErrorFileToken = null,
                    Message = "File import không có dữ liệu hoặc không đúng định dạng."
                };

            for (int i = 0; i < rows.Count; i++)
            {
                rows[i].RowIndex = i + 2;
            }

            // Load the specific chosen range only
            var chosenRange = await _configRepository.GetAll()
                .Where(c => c.Id == serialRangeId && c.ProviderOrgId == providerOrgId && c.Status == 1)
                .FirstOrDefaultAsync();

            if (chosenRange == null)
                return new ImportBatchResultDto { Success = false, ErrorCount = -1, TotalRows = 0 };

            long rangeFrom = long.Parse(chosenRange.SerialFrom);
            long rangeTo   = long.Parse(chosenRange.SerialTo);

            var fileSerials = rows.Where(r => !string.IsNullOrWhiteSpace(r.Serial)).Select(r => r.Serial).Distinct().ToList();
            var fileEtags = rows.Where(r => !string.IsNullOrWhiteSpace(r.EtagNumber)).Select(r => r.EtagNumber).Distinct().ToList();

            var existingSerialsInDb = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var existingEtagsInCardDb = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var existingEtagsInBindingDb = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (fileSerials.Count > 0)
            {
                var serialResult = await _batchRepository.ExecuteQueryAsync<string>(
                    "SELECT serial FROM rfid_owner.rfid_card WHERE serial = ANY(@Serials)",
                    new { Serials = fileSerials.ToArray() }
                );
                existingSerialsInDb = new HashSet<string>(serialResult, StringComparer.OrdinalIgnoreCase);
            }

            if (fileEtags.Count > 0)
            {
                var etagCardResult = await _batchRepository.ExecuteQueryAsync<string>(
                    "SELECT etag_number FROM rfid_owner.rfid_card WHERE etag_number = ANY(@Etags)",
                    new { Etags = fileEtags.ToArray() }
                );
                existingEtagsInCardDb = new HashSet<string>(etagCardResult, StringComparer.OrdinalIgnoreCase);

                var etagBindingResult = await _batchRepository.ExecuteQueryAsync<string>(
                    "SELECT etag_number FROM rfid_owner.card_etag_binding WHERE etag_number = ANY(@Etags) AND is_active = true",
                    new { Etags = fileEtags.ToArray() }
                );
                existingEtagsInBindingDb = new HashSet<string>(etagBindingResult, StringComparer.OrdinalIgnoreCase);
            }

            var serialCounts = rows.Where(r => !string.IsNullOrEmpty(r.Serial)).GroupBy(r => r.Serial).ToDictionary(g => g.Key, g => g.Count());
            var etagCounts = rows.Where(r => !string.IsNullOrEmpty(r.EtagNumber)).GroupBy(r => r.EtagNumber).ToDictionary(g => g.Key, g => g.Count());

            long minSerialInFile = long.MaxValue;
            long maxSerialInFile = long.MinValue;

            foreach (var row in rows)
            {
                // a. Serial null/empty
                if (string.IsNullOrWhiteSpace(row.Serial))
                {
                    AppendError(row, "Serial không được để trống");
                }
                else
                {
                    bool isNumeric = long.TryParse(row.Serial, out long serialNum);
                    
                    // c. & d. Serial ranges check
                    if (!isNumeric || serialNum < rangeFrom || serialNum > rangeTo)
                    {
                        AppendError(row, "Serial nằm ngoài dải cho phép");
                    }
                    else
                    {
                        if (serialNum < minSerialInFile) minSerialInFile = serialNum;
                        if (serialNum > maxSerialInFile) maxSerialInFile = serialNum;
                    }

                    // e. Duplicate Serial within the file
                    if (serialCounts.TryGetValue(row.Serial, out int scCount) && scCount > 1)
                    {
                        AppendError(row, "Serial trùng lặp trong file");
                    }

                    // g. Serial already exists in rfid_card
                    if (existingSerialsInDb.Contains(row.Serial))
                    {
                        AppendError(row, "Serial đã tồn tại trong hệ thống");
                    }
                }

                // b. EtagNumber null/empty
                if (string.IsNullOrWhiteSpace(row.EtagNumber))
                {
                    AppendError(row, "EtagNumber không được để trống");
                }
                else
                {
                    // f. Duplicate EtagNumber within the file
                    if (etagCounts.TryGetValue(row.EtagNumber, out int ecCount) && ecCount > 1)
                    {
                        AppendError(row, "EtagNumber trùng lặp trong file");
                    }

                    // h. EtagNumber already exists in rfid_card or card_etag_binding
                    if (existingEtagsInCardDb.Contains(row.EtagNumber) || existingEtagsInBindingDb.Contains(row.EtagNumber))
                    {
                        AppendError(row, "EtagNumber đã tồn tại trong hệ thống");
                    }
                }
            }

            if (rows.Any(r => r.HasError))
            {
                var fileDto = _invalidRowExporter.ExportToFile(rows);
                return new ImportBatchResultDto
                {
                    Success = false,
                    ErrorCount = rows.Count(r => r.HasError),
                    TotalRows = rows.Count,
                    ErrorFileToken = fileDto.FileToken
                };
            }

            // Fallback parameters if something goes wrong with parsing max/min
            string calculatedSerialFrom = minSerialInFile != long.MaxValue ? minSerialInFile.ToString() : chosenRange.SerialFrom;
            string calculatedSerialTo   = maxSerialInFile != long.MinValue ? maxSerialInFile.ToString() : chosenRange.SerialTo;

            // Extra pre-check to prevent duplicate key constraint exceptions on the batch table level
            var duplicateBatchCheck = await _batchRepository.ExecuteQueryAsync<long>(@"
                SELECT batch_id FROM rfid_owner.provider_serial_batch 
                WHERE provider_org_id = @ProviderOrgId AND serial_from = @SerialFrom AND serial_to = @SerialTo",
                new { ProviderOrgId = providerOrgId, SerialFrom = calculatedSerialFrom, SerialTo = calculatedSerialTo });

            if (duplicateBatchCheck.Any())
            {
                return new ImportBatchResultDto
                {
                    Success = false,
                    TotalRows = rows.Count,
                    ErrorCount = rows.Count,
                    Message = $"Dải số Serial thực tế từ {calculatedSerialFrom} đến {calculatedSerialTo} đã được đăng ký ở một lô hàng trước đó."
                };
            }

            var batchCode = "BATCH-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            var context = await _dbContextProvider.GetDbContextAsync();
            var connection = context.Database.GetDbConnection();
            var transaction = context.Database.CurrentTransaction?.GetDbTransaction();

            var batchInsertSql = @"
                INSERT INTO rfid_owner.provider_serial_batch (
                    batch_code, provider_org_id, goods_id, serial_from, serial_to, 
                    total_quantity, status, note, created_by, created_at, updated_at
                ) VALUES (
                    @BatchCode, @ProviderOrgId, @GoodsId, @SerialFrom, @SerialTo,
                    @TotalQuantity, @Status, @Note, @CreatedBy, NOW(), NOW()
                ) RETURNING batch_id;";

            var batchParams = new
            {
                BatchCode = batchCode,
                ProviderOrgId = providerOrgId,
                GoodsId = goodsId,
                SerialFrom = calculatedSerialFrom,
                SerialTo = calculatedSerialTo,
                TotalQuantity = rows.Count,
                Status = 2,
                Note = (string)null,
                CreatedBy = createdByStaffId > 0 ? createdByStaffId : (AbpSession.UserId ?? 0)
            };

            var batchId = await connection.ExecuteScalarAsync<long>(batchInsertSql, batchParams, transaction);

            var cardInsertSql = @"
                INSERT INTO rfid_owner.rfid_card (
                    serial, serial_search, etag_number, itc, pid, batch_id, goods_id, provider_org_id, goods_status, stock_status, created_at, updated_at, instock_at, expiry_date
                ) VALUES (
                    @Serial, @SerialSearch, @EtagNumber, NULL, NULL, @BatchId, @GoodsId, @ProviderOrgId, 1, 1, NOW(), NOW(), NOW(), @ExpiryDate
                ) RETURNING card_id;";

            var bindingInsertSql = @"
                INSERT INTO rfid_owner.card_etag_binding (
                    card_id, serial, etag_number, itc, pid, is_active, bound_by, bound_at
                ) VALUES (
                    @CardId, @Serial, @EtagNumber, NULL, NULL, true, @BoundBy, NOW()
                ) RETURNING binding_id;";

            var cardIds = new List<long>();
            foreach (var row in rows)
            {
                var cardParams = new
                {
                    Serial = row.Serial,
                    SerialSearch = row.Serial.ToLower(),
                    EtagNumber = row.EtagNumber,
                    BatchId = batchId,
                    GoodsId = goodsId,
                    ProviderOrgId = providerOrgId,
                    ExpiryDate = expiryDate.Date
                };

                var cardId = await connection.ExecuteScalarAsync<long>(cardInsertSql, cardParams, transaction);
                cardIds.Add(cardId);

                var bindingParams = new
                {
                    CardId = cardId,
                    Serial = row.Serial,
                    EtagNumber = row.EtagNumber,
                    BoundBy = createdByStaffId > 0 ? createdByStaffId : (AbpSession.UserId ?? 0)
                };

                await connection.ExecuteScalarAsync<long>(bindingInsertSql, bindingParams, transaction);
            }

            // 2a — Insert inventory_movement (1 record for the whole batch)
            var movementInsertSql = @"
                INSERT INTO rfid_owner.inventory_movement
                    (movement_code, order_id, movement_type, status,
                     from_org_id, to_org_id, import_staff_id,
                     note, started_at, completed_at, created_at, updated_at)
                VALUES
                    (@MovementCode, NULL, @MovementType, @Status,
                     @FromOrgId, NULL, @ImportStaffId,
                     @Note, NOW(), NOW(), NOW(), NOW())
                RETURNING movement_id";

            var newMovementId = await connection.ExecuteScalarAsync<long>(movementInsertSql, new
            {
                MovementCode  = "MOV-IMPORT-" + batchCode,
                MovementType  = 1,   // inbound from provider
                Status        = 2,   // completed immediately
                FromOrgId     = providerOrgId,
                ImportStaffId = createdByStaffId > 0 ? createdByStaffId : (AbpSession.UserId ?? 0),
                Note          = $"Import trực tiếp từ file Excel, lô {batchCode}"
            }, transaction: transaction);

            // 2b — Bulk insert inventory_movement_serial (1 row per card)
            var movementSerials = rows.Select((row, i) => new
            {
                MovementId     = newMovementId,
                CardId         = cardIds[i],
                Serial         = row.Serial,
                EtagNumber     = row.EtagNumber,
                OldOrgId       = (long?)null,
                NewOrgId       = (long?)null,
                OldGoodsStatus = (int?)null,
                NewGoodsStatus = (int?)1,
                OldStockStatus = (int?)null,
                NewStockStatus = (int?)1
            }).ToList();

            var movementSerialSql = @"
                INSERT INTO rfid_owner.inventory_movement_serial
                    (movement_id, card_id, serial, etag_number,
                     old_org_id, new_org_id,
                     old_goods_status, new_goods_status,
                     old_stock_status, new_stock_status,
                     created_at)
                VALUES
                    (@MovementId, @CardId, @Serial, @EtagNumber,
                     @OldOrgId, @NewOrgId,
                     @OldGoodsStatus, @NewGoodsStatus,
                     @OldStockStatus, @NewStockStatus,
                     NOW())";

            await connection.ExecuteAsync(movementSerialSql, movementSerials, transaction: transaction);

            // 2c — Upsert inventory_balance
            var balanceCheckSql = @"
                SELECT balance_id FROM rfid_owner.inventory_balance
                WHERE org_id IS NULL
                  AND goods_id = @GoodsId
                  AND provider_org_id = @ProviderOrgId
                  AND goods_status = 1
                  AND stock_status = 1";

            var existingBalanceId = await connection.ExecuteScalarAsync<long?>(
                balanceCheckSql,
                new { GoodsId = goodsId, ProviderOrgId = providerOrgId },
                transaction: transaction);

            if (existingBalanceId.HasValue)
            {
                var updateBalanceSql = @"
                    UPDATE rfid_owner.inventory_balance
                    SET quantity           = quantity + @Qty,
                        available_quantity = available_quantity + @Qty,
                        updated_at         = NOW()
                    WHERE balance_id = @BalanceId";

                await connection.ExecuteAsync(updateBalanceSql, new
                {
                    Qty       = rows.Count,
                    BalanceId = existingBalanceId.Value
                }, transaction: transaction);
            }
            else
            {
                var insertBalanceSql = @"
                    INSERT INTO rfid_owner.inventory_balance
                        (org_id, goods_id, provider_org_id, goods_status,
                         stock_status, quantity, available_quantity, updated_at)
                    VALUES
                        (NULL, @GoodsId, @ProviderOrgId, 1,
                         1, @Qty, @Qty, NOW())";

                await connection.ExecuteAsync(insertBalanceSql, new
                {
                    GoodsId       = goodsId,
                    ProviderOrgId = providerOrgId,
                    Qty           = rows.Count
                }, transaction: transaction);
            }

            return new ImportBatchResultDto
            {
                Success = true,
                TotalRows = rows.Count,
                BatchCode = batchCode
            };
        }
        public async Task<BatchDetailDto> GetBatchDetailAsync(long batchId)
        {
            var batchQuery = _batchRepository.GetAll();
            var orgQuery   = _orgRepository.GetAll();
            var goodsQuery = _goodsRepository.GetAll();
            var staffQuery = _staffRepository.GetAll();

            var query = from b in batchQuery
                        join o in orgQuery   on b.ProviderOrgId equals o.Id into orgJoined
                        from org in orgJoined.DefaultIfEmpty()
                        join g in goodsQuery on b.GoodsId equals g.Id into goodsJoined
                        from gds in goodsJoined.DefaultIfEmpty()
                        join s in staffQuery on b.CreatedBy equals s.Id into staffJoined
                        from stf in staffJoined.DefaultIfEmpty()
                        where b.Id == batchId
                        select new BatchDetailDto
                        {
                            BatchId      = b.Id,
                            BatchCode    = b.BatchCode,
                            Status       = b.Status,
                            SerialFrom   = b.SerialFrom,
                            SerialTo     = b.SerialTo,
                            TotalQuantity = b.TotalQuantity,
                            Note         = b.Note,
                            CreatedAt    = b.CreatedAt,
                            ProviderName = org != null ? org.OrgName : string.Empty,
                            GoodsName    = gds != null ? gds.GoodsName : string.Empty,
                            CreatedByName = stf != null ? stf.StaffName : string.Empty
                        };

            var result = await query.FirstOrDefaultAsync();
            if (result != null)
            {
                var expiryDateResult = await _batchRepository.ExecuteQueryAsync<DateTime?>(
                    "SELECT MAX(expiry_date) FROM rfid_owner.rfid_card WHERE batch_id = @BatchId",
                    new { BatchId = batchId }
                );
                result.ExpiryDate = expiryDateResult.FirstOrDefault();
            }
            return result;
        }

        public async Task<PagedResultDto<BatchCardListDto>> GetCardsByBatchAsync(GetCardsByBatchInput input)
        {
            var cardQuery = _cardRepository.GetAll();
            var orgQuery  = _orgRepository.GetAll();

            var query = from c in cardQuery
                        join o in orgQuery on c.CurrentOrgId equals o.Id into orgJoined
                        from org in orgJoined.DefaultIfEmpty()
                        where c.BatchId == input.BatchId
                        select new BatchCardListDto
                        {
                            CardId         = c.Id,
                            Serial         = c.Serial,
                            EtagNumber     = c.EtagNumber,
                            StockStatus    = c.StockStatus,
                            CurrentOrgName = org != null ? org.OrgName : "Kho trung tâm",
                            InstockAt      = c.InstockAt,
                            ExpiryDate     = c.ExpiryDate
                        };

            query = query.WhereIf(input.StockStatus.HasValue, x => x.StockStatus == input.StockStatus.Value);

            var totalCount = await query.CountAsync();

            string sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "Serial asc" : input.Sorting;
            var items = await query
                .OrderBy(sorting)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<BatchCardListDto>(totalCount, items);
        }

        private void AppendError(ImportBatchRowDto row, string message)
        {
            if (string.IsNullOrWhiteSpace(row.ErrorReason))
            {
                row.ErrorReason = message;
            }
            else
            {
                row.ErrorReason += "; " + message;
            }
        }
    }
}
