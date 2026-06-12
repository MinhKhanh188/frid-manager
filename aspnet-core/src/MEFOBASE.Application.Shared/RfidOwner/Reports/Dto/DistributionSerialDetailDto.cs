using System;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class DistributionSerialDetailDto
    {
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string GoodsName { get; set; }
        public int? OldStockStatus { get; set; }
        public int? NewStockStatus { get; set; }
        public string OldOrgName { get; set; }
        public string NewOrgName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
