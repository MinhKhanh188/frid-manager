using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class GetDistributionSummaryInput : PagedAndSortedResultRequestDto
    {
        public string FromOrgCode { get; set; }
        public string ToOrgCode { get; set; }
        public int? OrderType { get; set; }
        public int? Status { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
    }
}
