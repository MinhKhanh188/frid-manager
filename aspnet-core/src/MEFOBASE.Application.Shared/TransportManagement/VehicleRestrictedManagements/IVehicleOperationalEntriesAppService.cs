using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements
{
    public interface IVehicleOperationalEntriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetVehicleOperationalEntryForViewDto>> GetAll(GetAllVehicleOperationalEntriesInput input);

        Task<GetVehicleOperationalEntryForViewDto> GetVehicleOperationalEntryForView(long id);

        Task<GetVehicleOperationalEntryForEditOutput> GetVehicleOperationalEntryForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditVehicleOperationalEntryDto input);

        Task Delete(EntityDto<long> input);

        Task<List<VehicleOperationalEntryVehicleRestrictedManagementLookupTableDto>> GetAllVehicleRestrictedManagementForTableDropdown();

    }
}