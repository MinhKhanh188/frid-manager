using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using Abp.Collections.Extensions;
using MEFOBASE.DataExporting.Excel.MiniExcel;
using MEFOBASE.RfidOwner.Batches.Dto;

namespace MEFOBASE.RfidOwner.Batches
{
    public class BatchImportExcelReader : MiniExcelExcelImporterBase<ImportBatchRowDto>
    {
        public List<ImportBatchRowDto> GetRowsFromExcel(byte[] fileBytes)
        {
            var allRows = ProcessExcelFile(fileBytes, ProcessRow);
            // ProcessExcelFile already skips the header row (useHeaderRow: true).
            // The template has 3 additional non-data rows at the top:
            //   index 0 → info bar
            //   index 1 → example row 1
            //   index 2 → example row 2
            // Skip them by slicing from index 3 onward.
            return allRows.Count > 3 ? allRows.Skip(3).ToList() : new List<ImportBatchRowDto>();
        }

        private ImportBatchRowDto ProcessRow(dynamic row)
        {
            var serial = (row as ExpandoObject).GetOrDefault("Serial")?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(serial)) return null;

            return new ImportBatchRowDto
            {
                Serial     = serial,
                EtagNumber = ((row as ExpandoObject).GetOrDefault("Etag") ?? (row as ExpandoObject).GetOrDefault("EtagNumber"))?.ToString()?.Trim()
            };
        }
    }
}
