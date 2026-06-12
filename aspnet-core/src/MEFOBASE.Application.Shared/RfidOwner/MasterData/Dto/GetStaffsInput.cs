using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class GetStaffsInput : PagedAndSortedResultRequestDto
    {
        public string StaffCode { get; set; }
        public string StaffName { get; set; }
        public int? StaffType { get; set; }
        public long? OrgId { get; set; }
        public int? Status { get; set; }
    }
}
