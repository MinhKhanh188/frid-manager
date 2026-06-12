using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots
{
    public interface IPilotApprovalAppService : IApplicationService
    {
        Task<PagedResultDto<GetPilotApprovalRequestsForViewDto>> GetAll(GetAllPilotApprovalRequestsInput input);

        Task<GetPilotApprovalRequestsForViewDto> GetPilotApprovalForView(int id);

        Task<FileDto> GetPilotApprovalToExcel(GetAllPilotApprovalRequestsForExcelInput input);

        Task<List<PilotApprovalRequestsUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<PilotApprovalRequestsAirTransportPilotLookupTableDto>> GetAllAirTransportPilotForTableDropdown(int? id);

    }
}