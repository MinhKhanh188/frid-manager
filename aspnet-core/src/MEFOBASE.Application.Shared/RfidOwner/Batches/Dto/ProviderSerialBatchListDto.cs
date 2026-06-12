using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class ProviderSerialBatchListDto : EntityDto<long>
    {
        public string BatchCode { get; set; }
        public long ProviderOrgId { get; set; }
        public string ProviderName { get; set; }
        public long GoodsId { get; set; }
        public string GoodsName { get; set; }
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public int TotalQuantity { get; set; }
        public int Status { get; set; }
        public string Note { get; set; }
        public string CreatedByStaffName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
