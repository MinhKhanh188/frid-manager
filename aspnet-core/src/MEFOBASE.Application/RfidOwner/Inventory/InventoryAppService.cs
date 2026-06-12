using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner;
using MEFOBASE.RfidOwner.Inventory.Dto;
using MEFOBASE.RfidOwner.Cards.Dto;

namespace MEFOBASE.RfidOwner.Inventory
{
    [AbpAuthorize]
    public class InventoryAppService : MEFOBASEAppServiceBase, IInventoryAppService
    {
        private readonly IRfidRepositoryBase<InventoryBalance> _balanceRepository;
        private readonly IRfidRepositoryBase<RfidCard> _cardRepository;

        public InventoryAppService(
            IRfidRepositoryBase<InventoryBalance> balanceRepository,
            IRfidRepositoryBase<RfidCard> cardRepository)
        {
            _balanceRepository = balanceRepository;
            _cardRepository = cardRepository;
        }

        public async Task<PagedResultDto<InventoryBalanceSummaryDto>> GetPagedInventoryBalancesAsync(GetInventoryBalancesInput input)
        {
            var countSql = @"
                SELECT COUNT(1) 
                FROM rfid_owner.inventory_balance b
                LEFT JOIN rfid_owner.organization o ON b.org_id = o.org_id
                LEFT JOIN rfid_owner.goods g ON b.goods_id = g.goods_id
                WHERE (@OrgCode IS NULL OR o.org_code = @OrgCode)
                  AND (@GoodsCode IS NULL OR g.goods_code = @GoodsCode)";

            var totalCount = await _balanceRepository.ExecuteQueryAsync<int>(countSql, input);
            if (totalCount[0] == 0)
            {
                return new PagedResultDto<InventoryBalanceSummaryDto>(0, new List<InventoryBalanceSummaryDto>());
            }

            var dataSql = $@"
                SELECT 
                    b.balance_id AS Id,
                    o.org_code AS OrgCode,
                    o.org_name AS OrgName,
                    g.goods_code AS GoodsCode,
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
                WHERE (@OrgCode IS NULL OR o.org_code = @OrgCode)
                  AND (@GoodsCode IS NULL OR g.goods_code = @GoodsCode)
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "b.updated_at DESC" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _balanceRepository.ExecuteQueryAsync<InventoryBalanceSummaryDto>(dataSql, input);
            return new PagedResultDto<InventoryBalanceSummaryDto>(totalCount[0], items);
        }

        public async Task<PagedResultDto<RfidCardListDto>> GetPagedCardLookupAsync(GetRfidCardsInput input)
        {
            var conditionSql = @"
                WHERE (@Serial IS NULL OR c.serial LIKE '%' || @Serial || '%')
                  AND (@EtagNumber IS NULL OR c.etag_number LIKE '%' || @EtagNumber || '%')
                  AND (@StockStatus IS NULL OR c.stock_status = @StockStatus)
                  AND (@CurrentOrgCode IS NULL OR co.org_code = @CurrentOrgCode)
                  AND (@FromDate::timestamptz IS NULL OR c.instock_at >= @FromDate::timestamptz)
                  AND (@ToDate::timestamptz IS NULL OR c.instock_at <= @ToDate::timestamptz)";

            var countSql = $@"
                SELECT COUNT(1) 
                FROM rfid_owner.rfid_card c 
                LEFT JOIN rfid_owner.organization co ON c.current_org_id = co.org_id
                {conditionSql}";
                
            var totalCount = await _cardRepository.ExecuteQueryAsync<int>(countSql, input);

            if (totalCount[0] == 0)
            {
                return new PagedResultDto<RfidCardListDto>(0, new List<RfidCardListDto>());
            }

            var dataSql = $@"
                SELECT 
                    c.card_id AS Id,
                    c.serial AS Serial,
                    c.etag_number AS EtagNumber,
                    c.itc AS Itc,
                    c.pid AS Pid,
                    c.batch_id AS BatchId,
                    g.goods_code AS GoodsCode,
                    g.goods_name AS GoodsName,
                    p.org_name AS ProviderName,
                    c.goods_status AS GoodsStatus,
                    c.stock_status AS StockStatus,
                    co.org_code AS CurrentOrgCode,
                    co.org_name AS CurrentOrgName,
                    c.instock_at AS InstockAt,
                    c.outstock_at AS OutstockAt,
                    c.expiry_date AS ExpiryDate
                FROM rfid_owner.rfid_card c
                LEFT JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                LEFT JOIN rfid_owner.organization p ON c.provider_org_id = p.org_id
                LEFT JOIN rfid_owner.organization co ON c.current_org_id = co.org_id
                {conditionSql}
                ORDER BY {(string.IsNullOrEmpty(input.Sorting) ? "c.created_at DESC" : input.Sorting)}
                LIMIT @MaxResultCount OFFSET @SkipCount";

            var items = await _cardRepository.ExecuteQueryAsync<RfidCardListDto>(dataSql, input);
            return new PagedResultDto<RfidCardListDto>(totalCount[0], items);
        }

        public async Task<InventoryDashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var sql = @"
                SELECT
                    COUNT(*)::int AS TotalInStock,
                    COUNT(DISTINCT CASE WHEN sub.qty < 10 THEN sub.goods_id END)::int AS TotalLowStockGoods,
                    SUM(CASE WHEN c.expiry_date <= NOW() + interval '3 days' AND c.expiry_date >= NOW() THEN 1 ELSE 0 END)::int AS TotalExpiringCards,
                    COUNT(DISTINCT c.goods_id)::int AS TotalGoodsTypes
                FROM rfid_owner.rfid_card c
                LEFT JOIN (
                    SELECT goods_id, COUNT(*) AS qty
                    FROM rfid_owner.rfid_card
                    WHERE stock_status = 1
                    GROUP BY goods_id
                ) sub ON sub.goods_id = c.goods_id
                WHERE c.stock_status = 1";

            var result = await _cardRepository.ExecuteQueryAsync<InventoryDashboardSummaryDto>(sql, new { });
            return result.Count > 0 ? result[0] : new InventoryDashboardSummaryDto();
        }

        public async Task<List<LowStockGoodsDto>> GetLowStockGoodsAsync()
        {
            var sql = @"
                SELECT
                    g.goods_code AS GoodsCode,
                    g.goods_name AS GoodsName,
                    COUNT(c.card_id)::int AS Quantity
                FROM rfid_owner.rfid_card c
                JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                WHERE c.stock_status = 1
                GROUP BY g.goods_code, g.goods_name
                HAVING COUNT(c.card_id) < 10
                ORDER BY COUNT(c.card_id) ASC";

            return await _cardRepository.ExecuteQueryAsync<LowStockGoodsDto>(sql, new { });
        }

        public async Task<List<ExpiringCardDto>> GetExpiringCardsAsync()
        {
            var sql = @"
                SELECT
                    c.serial AS Serial,
                    g.goods_name AS GoodsName,
                    c.expiry_date AS ExpiryDate
                FROM rfid_owner.rfid_card c
                JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                WHERE c.stock_status = 1
                  AND c.expiry_date IS NOT NULL
                  AND c.expiry_date >= NOW()
                  AND c.expiry_date <= NOW() + interval '3 days'
                ORDER BY c.expiry_date ASC";

            return await _cardRepository.ExecuteQueryAsync<ExpiringCardDto>(sql, new { });
        }

        public async Task<List<StockByGoodsDto>> GetStockByGoodsAsync()
        {
            var sql = @"
                SELECT
                    g.goods_code AS GoodsCode,
                    g.goods_name AS GoodsName,
                    COUNT(c.card_id)::int AS Quantity
                FROM rfid_owner.rfid_card c
                JOIN rfid_owner.goods g ON c.goods_id = g.goods_id
                WHERE c.stock_status = 1
                GROUP BY g.goods_code, g.goods_name
                ORDER BY COUNT(c.card_id) DESC
                LIMIT 10";

            return await _cardRepository.ExecuteQueryAsync<StockByGoodsDto>(sql, new { });
        }

        public async Task<List<StockByProviderDto>> GetStockByProviderAsync()
        {
            var sql = @"
                SELECT
                    p.org_name AS ProviderName,
                    COUNT(c.card_id)::int AS Quantity
                FROM rfid_owner.rfid_card c
                JOIN rfid_owner.organization p ON c.provider_org_id = p.org_id
                WHERE c.stock_status = 1
                GROUP BY p.org_name
                ORDER BY COUNT(c.card_id) DESC";

            return await _cardRepository.ExecuteQueryAsync<StockByProviderDto>(sql, new { });
        }
    }
}
