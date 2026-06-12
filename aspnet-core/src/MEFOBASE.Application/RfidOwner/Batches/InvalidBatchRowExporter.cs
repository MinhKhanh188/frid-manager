using System.Collections.Generic;
using Abp.Dependency;
using MEFOBASE.DataExporting.Excel.MiniExcel;
using MEFOBASE.Dto;
using MEFOBASE.RfidOwner.Batches.Dto;
using MEFOBASE.Storage;

namespace MEFOBASE.RfidOwner.Batches
{
    public class InvalidBatchRowExporter : MiniExcelExcelExporterBase, ITransientDependency
    {
        public InvalidBatchRowExporter(ITempFileCacheManager tempFileCacheManager)
            : base(tempFileCacheManager) { }

        public FileDto ExportToFile(List<ImportBatchRowDto> rows)
        {
            var items = new List<Dictionary<string, object>>();
            foreach (var r in rows)
            {
                items.Add(new Dictionary<string, object>
                {
                    { "Serial",                                    r.Serial },
                    { "Etag",                                      r.EtagNumber },
                    { "Kết quả kiểm tra file (không nhập)",        r.ErrorReason ?? string.Empty }
                });
            }
            return CreateExcelPackage("import-batch-errors.xlsx", items);
        }
    }
}
