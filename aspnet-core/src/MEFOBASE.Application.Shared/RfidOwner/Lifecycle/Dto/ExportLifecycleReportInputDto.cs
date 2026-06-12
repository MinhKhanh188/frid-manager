using System;
using System.Collections.Generic;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class ExportLifecycleReportInputDto
    {
        public List<long> OrgIds { get; set; }
        public List<long> GoodsIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
