using Abp.Application.Services.Dto;

namespace MEFOBASE.VehicleControlManager.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}