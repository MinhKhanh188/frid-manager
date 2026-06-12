using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class GoodsGroup : Entity<long>
    {
        public string GoodsGroupCode { get; set; }
        public string GoodsGroupName { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
