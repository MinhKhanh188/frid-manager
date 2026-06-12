using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.Configuration.Dtos;
using MEFOBASE.Dto;

namespace MEFOBASE.Configuration
{
    public interface IConfigFieldsAppService : IApplicationService
    {
        Task<PagedResultDto<GetConfigFieldForViewDto>> GetAll(GetAllConfigFieldsInput input);

        Task<GetConfigFieldForViewDto> GetConfigFieldForView(int id);

        Task<GetConfigFieldForEditOutput> GetConfigFieldForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditConfigFieldDto input);

        Task Delete(EntityDto input);
    }
}