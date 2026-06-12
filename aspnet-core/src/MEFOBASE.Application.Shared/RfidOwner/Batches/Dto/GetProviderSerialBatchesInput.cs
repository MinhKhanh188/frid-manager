using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class GetProviderSerialBatchesInput : PagedAndSortedResultRequestDto
    {
        public long? ProviderOrgId { get; set; }
        public long? GoodsId { get; set; }
        public int? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string BatchCode { get; set; }
    }
}
