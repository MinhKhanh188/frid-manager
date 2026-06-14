using System;
namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class BatchDetailDto
    {
        public long BatchId { get; set; }
        public string BatchCode { get; set; }
        public int Status { get; set; }
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public int TotalQuantity { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ProviderName { get; set; }
        public string GoodsName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
