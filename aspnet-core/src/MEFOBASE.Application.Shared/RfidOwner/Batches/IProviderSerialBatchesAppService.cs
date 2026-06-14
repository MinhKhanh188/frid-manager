using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.Batches.Dto;

namespace MEFOBASE.RfidOwner.Batches
{
    public interface IProviderSerialBatchesAppService : IApplicationService
    {
        Task<PagedResultDto<ProviderSerialBatchListDto>> GetPagedBatches(GetProviderSerialBatchesInput input);
        Task<List<ProviderSerialConfigDto>> GetProviderSerialRangesAsync(long providerOrgId);
        Task<ImportBatchResultDto> ImportBatchFromExcelAsync(long providerOrgId, long goodsId, long serialRangeId, DateTime expiryDate, byte[] fileBytes, long createdByStaffId);
        Task<BatchDetailDto> GetBatchDetailAsync(long batchId);
        Task<PagedResultDto<BatchCardListDto>> GetCardsByBatchAsync(GetCardsByBatchInput input);
    }
}
