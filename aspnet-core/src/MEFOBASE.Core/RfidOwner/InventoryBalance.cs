using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class InventoryBalance : Entity<long>
    {
        public long? OrgId { get; set; }
        public long GoodsId { get; set; }
        public long? ProviderOrgId { get; set; }
        public int GoodsStatus { get; set; }
        public int StockStatus { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
