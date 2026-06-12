using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.Install.Dto;

namespace MEFOBASE.Install
{
    public interface IInstallAppService : IApplicationService
    {
        Task Setup(InstallDto input);

        AppSettingsJsonDto GetAppSettingsJson();

        CheckDatabaseOutput CheckDatabase();
    }
}