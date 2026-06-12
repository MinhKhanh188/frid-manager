using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Cards.Dto
{
    public class GetRfidCardsInput : PagedAndSortedResultRequestDto
    {
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public int? StockStatus { get; set; }
        public string CurrentOrgCode { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
