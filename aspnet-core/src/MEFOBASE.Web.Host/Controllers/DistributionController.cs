using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MEFOBASE.RfidOwner.Distribution;
using MEFOBASE.RfidOwner.Distribution.Dto;

namespace MEFOBASE.Web.Controllers
{
    public class DistributionController : MEFOBASEControllerBase
    {
        private readonly IInboundDistributionAppService _distributionAppService;

        public DistributionController(IInboundDistributionAppService distributionAppService)
        {
            _distributionAppService = distributionAppService;
        }

        [HttpPost]
        public async Task<FileResult> PreviewDistribution([FromBody] PreviewDistributionInput input)
        {
            var bytes = await _distributionAppService.PreviewDistributionAsync(input);
            var fileName = $"XemTruocPhanPhoi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        public async Task<FileResult> DistributeCards([FromBody] DistributeCardsInput input)
        {
            var bytes = await _distributionAppService.DistributeCardsAsync(input);
            var fileName = $"BienBanPhanPhoi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
