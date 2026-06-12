using System;
using System.Collections.Generic;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class GetLifecycleStatisticsInputDto
    {
        public List<long> OrgIds { get; set; }
        public List<long> GoodsIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Granularity { get; set; }
        public int SkipCount { get; set; }
        public int MaxResultCount { get; set; }
    }
}
