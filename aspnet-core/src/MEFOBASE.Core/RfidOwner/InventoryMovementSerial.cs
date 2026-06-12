using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class InventoryMovementSerial : Entity<long>
    {
        public long MovementId { get; set; }
        public long CardId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public long? OldOrgId { get; set; }
        public long? NewOrgId { get; set; }
        public int? OldGoodsStatus { get; set; }
        public int? NewGoodsStatus { get; set; }
        public int? OldStockStatus { get; set; }
        public int? NewStockStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
