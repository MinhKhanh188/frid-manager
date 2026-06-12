using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class ProviderSerialConfig : Entity<long>
    {
        public long ProviderOrgId { get; set; }
        public long? GoodsId { get; set; }
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
