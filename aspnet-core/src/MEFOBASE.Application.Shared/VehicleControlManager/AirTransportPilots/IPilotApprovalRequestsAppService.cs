using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots
{
    public interface IPilotApprovalRequestsAppService : IApplicationService
    {
        Task<PagedResultDto<GetPilotApprovalRequestsForViewDto>> GetAll(GetAllPilotApprovalRequestsInput input);

        Task<GetPilotApprovalRequestsForViewDto> GetPilotApprovalRequestsForView(int id);

        Task<GetPilotApprovalRequestsForEditOutput> GetPilotApprovalRequestsForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditPilotApprovalRequestsDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetPilotApprovalRequestsToExcel(GetAllPilotApprovalRequestsForExcelInput input);

        Task<List<PilotApprovalRequestsUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<PilotApprovalRequestsAirTransportPilotLookupTableDto>> GetAllAirTransportPilotForTableDropdown(int? id);

    }
}