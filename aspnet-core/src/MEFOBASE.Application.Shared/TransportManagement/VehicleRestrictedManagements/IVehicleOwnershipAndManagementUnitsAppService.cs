using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements
{
    public interface IVehicleOwnershipAndManagementUnitsAppService : IApplicationService
    {
        Task<PagedResultDto<GetVehicleOwnershipAndManagementUnitForViewDto>> GetAll(GetAllVehicleOwnershipAndManagementUnitsInput input);

        Task<GetVehicleOwnershipAndManagementUnitForViewDto> GetVehicleOwnershipAndManagementUnitForView(long id);

        Task<GetVehicleOwnershipAndManagementUnitForEditOutput> GetVehicleOwnershipAndManagementUnitForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditVehicleOwnershipAndManagementUnitDto input);

        Task Delete(EntityDto<long> input);

        Task<List<VehicleOwnershipAndManagementUnitCountryLookupTableDto>> GetAllCountryForTableDropdown();

    }
}