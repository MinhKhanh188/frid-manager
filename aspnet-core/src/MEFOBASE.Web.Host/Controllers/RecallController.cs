using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MEFOBASE.RfidOwner.Distribution;
using MEFOBASE.RfidOwner.Distribution.Dto;

namespace MEFOBASE.Web.Controllers
{
    public class RecallController : MEFOBASEControllerBase
    {
        private readonly IInboundDistributionAppService _distributionAppService;

        public RecallController(IInboundDistributionAppService distributionAppService)
        {
            _distributionAppService = distributionAppService;
        }

        [HttpPost]
        public async Task<FileResult> PreviewRecall([FromBody] PreviewRecallInput input)
        {
            var bytes = await _distributionAppService.PreviewRecallAsync(input);
            var fileName = $"XemTruocThuHoi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        public async Task<FileResult> RecallCards([FromBody] RecallCardsInput input)
        {
            var bytes = await _distributionAppService.RecallCardsAsync(input);
            var fileName = $"BienBanThuHoi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
