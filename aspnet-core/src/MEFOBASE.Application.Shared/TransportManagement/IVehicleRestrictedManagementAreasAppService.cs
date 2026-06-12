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
    public interface IVehicleRestrictedManagementAreasAppService : IApplicationService
    {
        Task<PagedResultDto<GetVehicleRestrictedManagementAreaForViewDto>> GetAll(GetAllVehicleRestrictedManagementAreasInput input);

        Task<GetVehicleRestrictedManagementAreaForViewDto> GetVehicleRestrictedManagementAreaForView(long id);

        Task<GetVehicleRestrictedManagementAreaForEditOutput> GetVehicleRestrictedManagementAreaForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditVehicleRestrictedManagementAreaDto input);

        Task Delete(EntityDto<long> input);

        Task<List<VehicleRestrictedManagementAreaRestrictedAreaLookupTableDto>> GetAllRestrictedAreaForTableDropdown();

        Task<List<VehicleRestrictedManagementAreaVehicleRestrictedManagementLookupTableDto>> GetAllVehicleRestrictedManagementForTableDropdown();

    }
}