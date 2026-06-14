using System;
using System.IO;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MEFOBASE.RfidOwner.Batches;
using MEFOBASE.RfidOwner.Batches.Dto;
using MEFOBASE.Storage;

namespace MEFOBASE.Web.Host.Controllers
{
    [Route("api/batch")]
    public class BatchImportController : AbpController
    {
        private readonly IProviderSerialBatchesAppService _batchService;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public BatchImportController(
            IProviderSerialBatchesAppService batchService,
            ITempFileCacheManager tempFileCacheManager)
        {
            _batchService = batchService;
            _tempFileCacheManager = tempFileCacheManager;
        }

        [HttpPost("import-excel")]
        public async Task<IActionResult> ImportExcel(
            [FromForm] long providerOrgId,
            [FromForm] long goodsId,
            [FromForm] long serialRangeId,
            [FromForm] DateTime expiryDate,
            [FromForm] long createdByStaffId,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            byte[] fileBytes;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                fileBytes = ms.ToArray();
            }

            var result = await _batchService.ImportBatchFromExcelAsync(
                providerOrgId, goodsId, serialRangeId, expiryDate, fileBytes, createdByStaffId);

            if (!result.Success)
            {
                if (string.IsNullOrEmpty(result.ErrorFileToken))
                {
                    return Ok(result);
                }

                // Return error Excel file as blob download
                var errorFileBytes = _tempFileCacheManager.GetFile(result.ErrorFileToken);
                return File(errorFileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "import-batch-errors.xlsx");
            }

            return Ok(result);
        }
    }
}
