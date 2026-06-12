using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.Dto;
using System.Collections.Generic;
using MEFOBASE.VehicleControlManager.CommercialPilots.Dtos;

namespace MEFOBASE.VehicleControlManager.CommercialPilots
{
    public interface ICommercialPilotsAppService : IApplicationService
    {
        Task<PagedResultDto<GetCommercialPilotForViewDto>> GetAll(GetAllCommercialPilotsInput input);

        Task<GetCommercialPilotForViewDto> GetCommercialPilotForView(long id);

        Task<GetCommercialPilotForEditOutput> GetCommercialPilotForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditCommercialPilotDto input);

        Task Delete(EntityDto<long> input);

        Task<FileDto> GetCommercialPilotsToExcel(GetAllCommercialPilotsForExcelInput input);

        Task<List<CommercialPilotCountryLookupTableDto>> GetAllCountryForTableDropdown();

    }
}