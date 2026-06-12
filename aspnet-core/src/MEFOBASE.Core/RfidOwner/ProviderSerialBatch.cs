using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class ProviderSerialBatch : Entity<long>
    {
        public string BatchCode { get; set; }
        public long ProviderOrgId { get; set; }
        public long GoodsId { get; set; }
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public int TotalQuantity { get; set; }
        public int Status { get; set; }
        public string Note { get; set; }
        public long? CreatedBy { get; set; }
        public long? CancelledBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
