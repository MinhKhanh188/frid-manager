using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}