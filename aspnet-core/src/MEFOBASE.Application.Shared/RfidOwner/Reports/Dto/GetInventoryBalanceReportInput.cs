using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class GetInventoryBalanceReportInput : PagedAndSortedResultRequestDto
    {
        public string OrgCode { get; set; }
        public string GoodsCode { get; set; }
        public int? StockStatus { get; set; }
        public string UpdatedAtFrom { get; set; } // YYYY-MM-DD string, cast to timestamptz in SQL
        public string UpdatedAtTo { get; set; }
    }
}
