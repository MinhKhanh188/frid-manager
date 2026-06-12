using System;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class CardLifecycleMasterDto
    {
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string GoodsName { get; set; }
        public short StockStatus { get; set; }
        public string CurrentOrgName { get; set; }
        public DateTime? InstockAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsNearExpiry { get; set; }
    }
}
