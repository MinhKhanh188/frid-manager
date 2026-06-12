using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.Editions.Dto;
using MEFOBASE.MultiTenancy.Dto;

namespace MEFOBASE.MultiTenancy
{
    public interface ITenantRegistrationAppService : IApplicationService
    {
        Task<RegisterTenantOutput> RegisterTenant(RegisterTenantInput input);

        Task<EditionsSelectOutput> GetEditionsForSelect();

        Task<EditionSelectDto> GetEdition(int editionId);
    }
}