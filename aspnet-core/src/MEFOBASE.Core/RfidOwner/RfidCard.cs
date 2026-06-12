using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class RfidCard : Entity<long>
    {
        public string Serial { get; set; }
        public string SerialSearch { get; set; }
        public string EtagNumber { get; set; }
        public string Itc { get; set; }
        public string Pid { get; set; }
        public long? BatchId { get; set; }
        public long GoodsId { get; set; }
        public long ProviderOrgId { get; set; }
        public int GoodsStatus { get; set; }
        public int StockStatus { get; set; }
        public long? CurrentOrgId { get; set; }
        public DateTime? InstockAt { get; set; }
        public DateTime? OutstockAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
