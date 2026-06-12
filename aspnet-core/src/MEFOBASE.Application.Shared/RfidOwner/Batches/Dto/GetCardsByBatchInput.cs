using Abp.Application.Services.Dto;
namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class GetCardsByBatchInput : PagedAndSortedResultRequestDto
    {
        public long BatchId { get; set; }
        public int? StockStatus { get; set; }
    }
}
