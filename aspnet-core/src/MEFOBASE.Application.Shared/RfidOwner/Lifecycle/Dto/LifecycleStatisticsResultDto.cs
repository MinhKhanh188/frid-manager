using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class LifecycleStatisticsResultDto
    {
        public List<StatusCountDto> StatusDistribution { get; set; }
        public List<OrgCountDto> OrgDistribution { get; set; }
        public List<TrendPointDto> Trend { get; set; }
        public PagedResultDto<NearExpiryCardDto> NearExpiryCards { get; set; }
    }
}
