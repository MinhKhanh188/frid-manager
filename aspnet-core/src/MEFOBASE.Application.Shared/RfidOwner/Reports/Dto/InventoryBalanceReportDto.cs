using System;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class InventoryBalanceReportDto
    {
        public string OrgName { get; set; }
        public string GoodsName { get; set; }
        public string ProviderName { get; set; }
        public int GoodsStatus { get; set; }
        public int StockStatus { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
