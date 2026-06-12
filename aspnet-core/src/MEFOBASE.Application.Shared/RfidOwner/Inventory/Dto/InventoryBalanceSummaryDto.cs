using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.RfidOwner.Inventory.Dto
{
    public class InventoryBalanceSummaryDto : EntityDto<long>
    {
        public string OrgCode { get; set; }
        public string OrgName { get; set; }
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public long? ProviderOrgId { get; set; }
        public string ProviderName { get; set; }
        public int GoodsStatus { get; set; }
        public int StockStatus { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
