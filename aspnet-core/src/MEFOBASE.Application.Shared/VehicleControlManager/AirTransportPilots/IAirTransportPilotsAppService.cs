using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.VehicleControlManager.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;

namespace MEFOBASE.VehicleControlManager
{
    public interface IAirTransportPilotsAppService : IApplicationService
    {
        Task<PagedResultDto<GetAirTransportPilotForViewDto>> GetAll(GetAllAirTransportPilotsInput input);

        Task<GetAirTransportPilotForViewDto> GetAirTransportPilotForView(long id);

        Task<GetAirTransportPilotForEditOutput> GetAirTransportPilotForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditAirTransportPilotDto input);

        Task Delete(EntityDto<long> input);

        Task<FileDto> GetAirTransportPilotsToExcel(GetAllAirTransportPilotsForExcelInput input);

        Task<List<AirTransportPilotCountryLookupTableDto>> GetAllCountryForTableDropdown();

    }
}