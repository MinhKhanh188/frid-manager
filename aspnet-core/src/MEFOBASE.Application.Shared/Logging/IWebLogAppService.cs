using Abp.Application.Services;
using MEFOBASE.Dto;
using MEFOBASE.Logging.Dto;

namespace MEFOBASE.Logging
{
    public interface IWebLogAppService : IApplicationService
    {
        GetLatestWebLogsOutput GetLatestWebLogs();

        FileDto DownloadWebLogs();
    }
}
