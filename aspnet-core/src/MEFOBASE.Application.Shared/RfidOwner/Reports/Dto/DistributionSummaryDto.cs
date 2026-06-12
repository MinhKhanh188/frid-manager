using System;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class DistributionSummaryDto
    {
        public long OrderId { get; set; }
        public string OrderCode { get; set; }
        public int OrderType { get; set; }
        public int Status { get; set; }
        public string FromOrgName { get; set; }
        public string ToOrgName { get; set; }
        public int TotalSerials { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
