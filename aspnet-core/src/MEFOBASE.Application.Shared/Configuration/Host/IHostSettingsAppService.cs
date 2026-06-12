using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.Configuration.Host.Dto;

namespace MEFOBASE.Configuration.Host
{
    public interface IHostSettingsAppService : IApplicationService
    {
        Task<HostSettingsEditDto> GetAllSettings();

        Task UpdateAllSettings(HostSettingsEditDto input);

        Task SendTestEmail(SendTestEmailInput input);
    }
}
