using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MEFOBASE.RfidOwner.Reports;
using MEFOBASE.RfidOwner.Reports.Dto;

namespace MEFOBASE.Web.Controllers
{
    public class ReportController : MEFOBASEControllerBase
    {
        private readonly IReportAppService _reportAppService;

        public ReportController(IReportAppService reportAppService)
        {
            _reportAppService = reportAppService;
        }

        [HttpPost]
        public async Task<FileResult> ExportInventoryBalanceReport([FromBody] GetInventoryBalanceReportInput input)
        {
            var bytes = await _reportAppService.ExportInventoryBalanceReportAsync(input);
            var fileName = $"inventory_balance_report_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        public async Task<FileResult> ExportInventorySnapshotReport([FromBody] GetInventorySnapshotReportInput input)
        {
            var bytes = await _reportAppService.ExportInventorySnapshotReportAsync(input);
            var fileName = $"inventory_snapshot_report_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        public async Task<FileResult> ExportDistributionReport([FromBody] GetDistributionSummaryInput input)
        {
            var bytes = await _reportAppService.ExportDistributionReportAsync(input);
            var fileName = $"distribution_report_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        public async Task<FileResult> ExportRecallReport([FromBody] GetDistributionSummaryInput input)
        {
            var bytes = await _reportAppService.ExportRecallReportAsync(input);
            var fileName = $"recall_report_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
