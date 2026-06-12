using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.RfidOwner.Cards.Dto
{
    public class RfidCardListDto : EntityDto<long>
    {
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string Itc { get; set; }
        public string Pid { get; set; }
        public long? BatchId { get; set; }
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public long ProviderOrgId { get; set; }
        public string ProviderName { get; set; }
        public int GoodsStatus { get; set; }
        public int StockStatus { get; set; }
        public string CurrentOrgCode { get; set; }
        public string CurrentOrgName { get; set; }
        public DateTime? InstockAt { get; set; }
        public DateTime? OutstockAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
