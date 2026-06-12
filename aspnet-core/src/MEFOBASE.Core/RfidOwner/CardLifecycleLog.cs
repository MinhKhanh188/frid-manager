using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class CardLifecycleLog : Entity<long>
    {
        public long CardId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public long? OldOrgId { get; set; }
        public long? NewOrgId { get; set; }
        public int? OldGoodsStatus { get; set; }
        public int? NewGoodsStatus { get; set; }
        public int? OldStockStatus { get; set; }
        public int? NewStockStatus { get; set; }
        public long? RefOrderId { get; set; }
        public long? RefMovementId { get; set; }
        public long? ChangedBy { get; set; }
        public long? ReasonId { get; set; }
        public string Note { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
