using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Distribution.Dto
{
    public class GetAvailableCardsInput : PagedAndSortedResultRequestDto
    {
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public string EtagNumber { get; set; }
        public long? GoodsId { get; set; }
        public long? BatchId { get; set; }
    }

    public class CardDistributionListDto
    {
        public long CardId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public string BatchCode { get; set; }
        public DateTime? ImportDate { get; set; }
    }

    public class GetAssignedCardsInput : PagedAndSortedResultRequestDto
    {
        public long TargetAgencyId { get; set; }
        public long? OrderId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
    }

    public class CardRecallListDto
    {
        public long CardId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string GoodsCode { get; set; }
        public string AgencyCode { get; set; }
        public string AgencyName { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class DistributeCardsInput
    {
        public long[] CardIds { get; set; }
        public long TargetAgencyId { get; set; }
        public string Note { get; set; }
    }

    public class RecallCardsInput
    {
        public long[] CardIds { get; set; }
        public long OrderId { get; set; }
        public string Note { get; set; }
    }

    public class GetAvailableCardIdsInput
    {
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public long? GoodsId { get; set; }
        public long? BatchId { get; set; }
        public int Quantity { get; set; }
    }

    public class PreviewDistributionInput
    {
        public long[] CardIds { get; set; }
    }

    // NEW — input for Table 1
    public class GetDistributionOrdersByAgencyInput : PagedAndSortedResultRequestDto
    {
        public long AgencyId { get; set; }
    }

    // NEW — row shape for Table 1
    public class DistributionOrderForRecallDto
    {
        public long OrderId { get; set; }
        public string OrderCode { get; set; }
        public int TotalQuantity { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string Note { get; set; }
    }

    // NEW — preview input for recall
    public class PreviewRecallInput
    {
        public long[] CardIds { get; set; }
    }
}
