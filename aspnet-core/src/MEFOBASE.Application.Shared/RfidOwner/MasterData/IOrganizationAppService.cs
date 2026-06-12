using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.MasterData.Dto;

namespace MEFOBASE.RfidOwner.MasterData
{
    public interface IOrganizationAppService : IApplicationService
    {
        Task<PagedResultDto<OrganizationListDto>> GetPagedOrganizations(GetOrganizationsInput input);
        Task<OrganizationDetailDto> GetOrganizationDetail(long id);
        Task<long> CreateOrganization(CreateOrUpdateOrganizationInput input);
        Task UpdateOrganization(CreateOrUpdateOrganizationInput input);
        Task DeactivateOrganization(long id);
    }
}
