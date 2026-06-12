using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class GetDomainValuesInput : PagedAndSortedResultRequestDto
    {
        public string DomainType { get; set; }
        public string Code { get; set; }
        public int? Status { get; set; }
    }
}
