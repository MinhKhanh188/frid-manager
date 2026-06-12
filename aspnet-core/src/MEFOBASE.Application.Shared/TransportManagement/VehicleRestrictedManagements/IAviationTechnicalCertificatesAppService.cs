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
    public interface IAviationTechnicalCertificatesAppService : IApplicationService
    {
        Task<PagedResultDto<GetAviationTechnicalCertificateForViewDto>> GetAll(GetAllAviationTechnicalCertificatesInput input);

        Task<GetAviationTechnicalCertificateForViewDto> GetAviationTechnicalCertificateForView(long id);

        Task<GetAviationTechnicalCertificateForEditOutput> GetAviationTechnicalCertificateForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditAviationTechnicalCertificateDto input);

        Task Delete(EntityDto<long> input);

        Task<List<AviationTechnicalCertificateDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown();

        Task<List<AviationTechnicalCertificateVehicleRestrictedManagementLookupTableDto>> GetAllVehicleRestrictedManagementForTableDropdown();

    }
}