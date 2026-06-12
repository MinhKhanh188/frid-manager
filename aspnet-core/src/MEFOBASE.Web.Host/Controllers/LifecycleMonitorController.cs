using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MEFOBASE.RfidOwner.Lifecycle;
using MEFOBASE.RfidOwner.Lifecycle.Dto;

namespace MEFOBASE.Web.Controllers
{
    public class LifecycleMonitorController : MEFOBASEControllerBase
    {
        private readonly ILifecycleMonitorAppService _lifecycleAppService;

        public LifecycleMonitorController(ILifecycleMonitorAppService lifecycleAppService)
        {
            _lifecycleAppService = lifecycleAppService;
        }

        [HttpPost]
        public async Task<FileResult> ExportLifecycleReport([FromBody] ExportLifecycleReportInputDto input)
        {
            var bytes = await _lifecycleAppService.ExportLifecycleReportAsync(input);
            var fileName = $"lifecycle_report_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
