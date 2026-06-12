using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.Configuration.Tenants.Dto;

namespace MEFOBASE.Configuration.Tenants
{
    public interface ITenantSettingsAppService : IApplicationService
    {
        Task<TenantSettingsEditDto> GetAllSettings();

        Task UpdateAllSettings(TenantSettingsEditDto input);

        Task ClearDarkLogo();

        Task ClearLightLogo();

        Task ClearCustomCss();
    }
}
