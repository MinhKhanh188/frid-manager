using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.TransportManagement.Aircrafts.Dtos;
using MEFOBASE.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.Aircrafts
{
    public interface IAircraftApprovalsAppService : IApplicationService
    {
        Task<PagedResultDto<GetAircraftApprovalForViewDto>> GetAll(GetAllAircraftApprovalsInput input);

        Task<GetAircraftApprovalForViewDto> GetAircraftApprovalForView(long id);

        Task<GetAircraftApprovalForEditOutput> GetAircraftApprovalForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditAircraftApprovalDto input);

        Task Delete(EntityDto<long> input);

        Task<FileDto> GetAircraftApprovalsToExcel(GetAllAircraftApprovalsForExcelInput input);

        Task<List<AircraftApprovalAircraftLookupTableDto>> GetAllAircraftForTableDropdown();

        Task<List<AircraftApprovalUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}