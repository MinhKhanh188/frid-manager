using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.Inventory.Dto;
using MEFOBASE.RfidOwner.Cards.Dto;

using System.Collections.Generic;

namespace MEFOBASE.RfidOwner.Inventory
{
    public interface IInventoryAppService : IApplicationService
    {
        Task<PagedResultDto<InventoryBalanceSummaryDto>> GetPagedInventoryBalancesAsync(GetInventoryBalancesInput input);
        Task<PagedResultDto<RfidCardListDto>> GetPagedCardLookupAsync(GetRfidCardsInput input);
        Task<InventoryDashboardSummaryDto> GetDashboardSummaryAsync();
        Task<List<LowStockGoodsDto>> GetLowStockGoodsAsync();
        Task<List<ExpiringCardDto>> GetExpiringCardsAsync();
        Task<List<StockByGoodsDto>> GetStockByGoodsAsync();
        Task<List<StockByProviderDto>> GetStockByProviderAsync();
    }
}
