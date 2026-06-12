using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using MEFOBASE.VehicleControlManager.CommercialPilots.Dtos;

namespace MEFOBASE.VehicleControlManager.CommercialPilots
{
    public interface ICommercialPilotApprovalAppService : IApplicationService
    {
        Task<PagedResultDto<GetCommercialPilotApprovalForViewDto>> GetAll(GetAllCommercialPilotApprovalInput input);

        Task<GetCommercialPilotApprovalForViewDto> GetPilotApprovalForView(int id);

        Task<FileDto> GetPilotApprovalToExcel(GetAllCommercialPilotApprovalForExcelInput input);

        Task<List<CommercialPilotApprovalUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<CommercialPilotApprovalLookupTableDto>> GetAllCommercialPilotForTableDropdown(int? id);

    }
}