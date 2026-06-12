using System;
using System.Collections.Generic;

namespace MEFOBASE.RfidOwner.Inventory.Dto
{
    public class InventoryDashboardSummaryDto
    {
        public int TotalInStock { get; set; }
        public int TotalLowStockGoods { get; set; }
        public int TotalExpiringCards { get; set; }
        public int TotalGoodsTypes { get; set; }
    }

    public class LowStockGoodsDto
    {
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public int Quantity { get; set; }
    }

    public class ExpiringCardDto
    {
        public string Serial { get; set; }
        public string GoodsName { get; set; }
        public DateTime ExpiryDate { get; set; }
    }

    public class StockByGoodsDto
    {
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public int Quantity { get; set; }
    }

    public class StockByProviderDto
    {
        public string ProviderName { get; set; }
        public int Quantity { get; set; }
    }
}
