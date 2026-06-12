using Abp.Application.Services.Dto;

namespace MEFOBASE.Common.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}