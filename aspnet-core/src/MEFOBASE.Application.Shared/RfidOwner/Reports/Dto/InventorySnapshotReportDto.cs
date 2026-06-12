using System;

namespace MEFOBASE.RfidOwner.Reports.Dto
{
    public class InventorySnapshotReportDto
    {
        public string OrgName { get; set; }
        public string GoodsName { get; set; }
        public int StockStatus { get; set; }
        public int Quantity { get; set; }
        public DateTime SnapshotDate { get; set; }
    }
}
