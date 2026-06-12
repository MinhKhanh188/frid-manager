using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements
{
    public interface IRestrictedAreaActivityLicensesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRestrictedAreaActivityLicenseForViewDto>> GetAll(GetAllRestrictedAreaActivityLicensesInput input);

        Task<GetRestrictedAreaActivityLicenseForViewDto> GetRestrictedAreaActivityLicenseForView(long id);

        Task<GetRestrictedAreaActivityLicenseForEditOutput> GetRestrictedAreaActivityLicenseForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditRestrictedAreaActivityLicenseDto input);

        Task Delete(EntityDto<long> input);

        Task<List<RestrictedAreaActivityLicenseDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown();

        Task<List<RestrictedAreaActivityLicenseVehicleRestrictedManagementLookupTableDto>> GetAllVehicleRestrictedManagementForTableDropdown();

        Task<List<RestrictedAreaActivityLicenseRestrictedAreaLookupTableDto>> GetAllRestrictedAreaForTableDropdown();

    }
}