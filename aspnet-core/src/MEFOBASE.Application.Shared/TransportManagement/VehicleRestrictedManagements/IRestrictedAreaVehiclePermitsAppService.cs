using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements
{
    public interface IRestrictedAreaVehiclePermMEFOBASEAppService : IApplicationService
    {
        Task<PagedResultDto<GetRestrictedAreaVehiclePermitForViewDto>> GetAll(GetAllRestrictedAreaVehiclePermMEFOBASEInput input);

        Task<GetRestrictedAreaVehiclePermitForViewDto> GetRestrictedAreaVehiclePermitForView(long id);

        Task<GetRestrictedAreaVehiclePermitForEditOutput> GetRestrictedAreaVehiclePermitForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditRestrictedAreaVehiclePermitDto input);

        Task Delete(EntityDto<long> input);

        Task<List<RestrictedAreaVehiclePermitDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown();

        Task<List<RestrictedAreaVehiclePermitAirportLookupTableDto>> GetAllAirportForTableDropdown();

        Task<List<RestrictedAreaVehiclePermitVehicleTypeLookupTableDto>> GetAllVehicleTypeForTableDropdown();

        Task<List<RestrictedAreaVehiclePermitRestrictedAreaLookupTableDto>> GetAllRestrictedAreaForTableDropdown();

        Task<List<RestrictedAreaVehiclePermitVehicleRestrictedManagementLookupTableDto>> GetAllVehicleRestrictedManagementForTableDropdown();

    }
}