using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class GetInventorySnapshotReportInput : PagedAndSortedResultRequestDto
    {
        public string SnapshotDate { get; set; } // required, YYYY-MM-DD
        public string OrgCode { get; set; }
        public string GoodsCode { get; set; }
    }
}
