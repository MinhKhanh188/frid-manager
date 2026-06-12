using System;
using System.Collections.Generic;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class DistributionOrderDetailDto
    {
        public long OrderId { get; set; }
        public string OrderCode { get; set; }
        public int OrderType { get; set; }
        public int Status { get; set; }
        public string FromOrgName { get; set; }
        public string ToOrgName { get; set; }
        public int TotalQuantity { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public List<DistributionSerialDetailDto> Serials { get; set; }
    }
}
