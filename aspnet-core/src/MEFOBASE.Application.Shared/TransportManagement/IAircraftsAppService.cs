using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement
{
    public interface IAircraftsAppService : IApplicationService
    {
        Task<PagedResultDto<GetAircraftForViewDto>> GetAll(GetAllAircraftsInput input);

        Task<GetAircraftForViewDto> GetAircraftForView(int id);

        Task<GetAircraftForEditOutput> GetAircraftForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditAircraftDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetAircraftsToExcel(GetAllAircraftsForExcelInput input);

        Task<List<AircraftAircraftTypeLookupTableDto>> GetAllAircraftTypeForTableDropdown();

        Task<List<AircraftExploitationTypeLookupTableDto>> GetAllExploitationTypeForTableDropdown();

        Task<List<AircraftAirlineLookupTableDto>> GetAllAirlineForTableDropdown();

    }
}