using System;
namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class BatchCardListDto
    {
        public long CardId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public int StockStatus { get; set; }
        public string CurrentOrgName { get; set; }
        public DateTime? InstockAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
