using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Inventory.Dto
{
    public class GetInventoryBalancesInput : PagedAndSortedResultRequestDto
    {
        public string OrgCode { get; set; }
        public string GoodsCode { get; set; }
    }
}
