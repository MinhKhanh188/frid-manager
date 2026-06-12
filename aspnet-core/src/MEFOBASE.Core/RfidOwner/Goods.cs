using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class Goods : Entity<long>
    {
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public long GoodsGroupId { get; set; }
        public int ManagementType { get; set; }
        public int ExpiryMonths { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
