using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using MEFOBASE.Authorization;
using MEFOBASE.RfidOwner.Inventory;
using MEFOBASE.RfidOwner.Inventory.Dto;
using ClosedXML.Excel;
using System.IO;
using System;

namespace MEFOBASE.Web.Controllers
{
    [AbpMvcAuthorize]
    public class InventoryController : MEFOBASEControllerBase
    {
        private readonly IInventoryAppService _inventoryService;

        public InventoryController(IInventoryAppService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpPost]
        public async Task<IActionResult> ExportInventoryBalance([FromBody] GetInventoryBalancesInput input)
        {
            // Remove pagination to get all rows
            input.MaxResultCount = int.MaxValue;
            input.SkipCount = 0;

            var result = await _inventoryService.GetPagedInventoryBalancesAsync(input);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Tồn kho");

            // Header row
            ws.Cell(1, 1).Value = "Mã tổ chức";
            ws.Cell(1, 2).Value = "Tên tổ chức";
            ws.Cell(1, 3).Value = "Mã loại hàng";
            ws.Cell(1, 4).Value = "Tên loại hàng";
            ws.Cell(1, 5).Value = "Nhà cung cấp";
            ws.Cell(1, 6).Value = "Trạng thái hàng";
            ws.Cell(1, 7).Value = "Trạng thái tồn";
            ws.Cell(1, 8).Value = "Số lượng";
            ws.Cell(1, 9).Value = "Sẵn sàng dùng";
            ws.Cell(1, 10).Value = "Cập nhật lúc";

            int row = 2;
            foreach (var item in result.Items)
            {
                ws.Cell(row, 1).Value = item.OrgCode ?? "Kho trung tâm";
                ws.Cell(row, 2).Value = item.OrgName ?? "Kho trung tâm";
                ws.Cell(row, 3).Value = item.GoodsCode;
                ws.Cell(row, 4).Value = item.GoodsName;
                ws.Cell(row, 5).Value = item.ProviderName;
                ws.Cell(row, 6).Value = item.GoodsStatus;
                ws.Cell(row, 7).Value = item.StockStatus;
                ws.Cell(row, 8).Value = item.Quantity;
                ws.Cell(row, 9).Value = item.AvailableQuantity;
                ws.Cell(row, 10).Value = item.UpdatedAt.ToString("dd/MM/yyyy HH:mm");
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();
            var fileName = $"TonKho_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
