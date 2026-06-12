using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement
{
    public interface IVehicleRestrictedManagementsAppService : IApplicationService
    {
        Task<PagedResultDto<GetVehicleRestrictedManagementForViewDto>> GetAll(GetAllVehicleRestrictedManagementsInput input);

        Task<GetVehicleRestrictedManagementForViewDto> GetVehicleManagementForView(int id);

        Task<GetVehicleManagementForEditOutput> GetVehicleManagementForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditVehicleRestrictedManagementDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetVehicleRestrictedManagementsToExcel(GetAllVehicleRestrictedManagementsForExcelInput input);

        Task<List<VehicleManagementVehicleTypeLookupTableDto>> GetAllVehicleTypeForTableDropdown();

        Task<List<VehicleManagementVehicleRestrictedAreaLookupTableDto>> GetAllVehicleRestrictedAreaForTableDropdown();

    }
}