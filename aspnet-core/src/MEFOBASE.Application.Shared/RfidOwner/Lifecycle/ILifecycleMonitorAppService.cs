using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.RfidOwner.Lifecycle.Dto;

namespace MEFOBASE.RfidOwner.Lifecycle
{
    public interface ILifecycleMonitorAppService : IApplicationService
    {
        Task<CardLifecycleTraceResultDto> GetCardLifecycleTraceAsync(GetCardLifecycleTraceInputDto input);
        Task<LifecycleStatisticsResultDto> GetLifecycleStatisticsAsync(GetLifecycleStatisticsInputDto input);
        Task<byte[]> ExportLifecycleReportAsync(ExportLifecycleReportInputDto input);
    }
}
