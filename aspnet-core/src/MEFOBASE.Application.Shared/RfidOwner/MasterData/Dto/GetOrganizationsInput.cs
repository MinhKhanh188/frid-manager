using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class GetOrganizationsInput : PagedAndSortedResultRequestDto
    {
        public string OrgCode { get; set; }
        public string OrgName { get; set; }
        public int? OrgType { get; set; }
        public int? Status { get; set; }
    }
}
