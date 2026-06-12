using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements
{
    public interface IRestrictedAreaVehicleInspectionsAppService : IApplicationService
    {
        Task<PagedResultDto<GetRestrictedAreaVehicleInspectionForViewDto>> GetAll(GetAllRestrictedAreaVehicleInspectionsInput input);

        Task<GetRestrictedAreaVehicleInspectionForViewDto> GetRestrictedAreaVehicleInspectionForView(long id);

        Task<GetRestrictedAreaVehicleInspectionForEditOutput> GetRestrictedAreaVehicleInspectionForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditRestrictedAreaVehicleInspectionDto input);

        Task Delete(EntityDto<long> input);

        Task<List<RestrictedAreaVehicleInspectionDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown();

        Task<List<RestrictedAreaVehicleInspectionVehicleRestrictedManagementLookupTableDto>> GetAllVehicleRestrictedManagementForTableDropdown();

    }
}