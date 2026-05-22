using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ToolBoxV2.Application.Common;


namespace ToolBoxV2.Infrastracture.Excel
{
    // Excel reader implementation using ClosedXML
    // Reads worksheet rows and maps cell values by header name

    public class ClosedXMLExcelReader : IExcelReader
    {        
        public async IAsyncEnumerable<ExcelRow> ReadAsync(
          ExcelReadRequest request,
          [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.FilePath))
                yield break;
            if (string.IsNullOrWhiteSpace(request.SheetName))
                yield break;

            using var workbook = new XLWorkbook(request.FilePath);
            var ws = workbook.Worksheet(request.SheetName);
            if (ws == null)
                yield break;
           
            var headerRow = ws.Row(request.HeaderRowIndex);

            // build map from header names to Excel column numbers
            var columnMap = BuildColumnMap(headerRow, request.ExpectedColumns);
           
            var currentRow = request.HeaderRowIndex + 1;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var row = ws.Row(currentRow);
                if (row.IsEmpty())
                    break;

                var excelRow = new ExcelRow();

                // Read only columns selected by the column map
                foreach (var kvp in columnMap)
                {
                    var colName = kvp.Key;
                    var colNumber = kvp.Value;

                    var cellVal = row.Cell(colNumber).Value;
                    excelRow.Cells[colName] = cellVal;
                }

                yield return excelRow;

                currentRow++;

                // let UI breathe
                await Task.Yield();
            }
        }

        // Builds header name -> column number map

        private Dictionary<string, int> BuildColumnMap(IXLRow headerRow, IReadOnlyList<string> expectedColumns)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
          
            var headerLookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in headerRow.Cells())
            {
                var text = cell.GetString();
                if (!string.IsNullOrWhiteSpace(text))                {
                   
                    headerLookup[text] = cell.Address.ColumnNumber;
                }
            }

            if (expectedColumns.Count == 0)
            {

                map = headerLookup
                    .Where(x => !string.IsNullOrEmpty(x.Key))
                    .ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

                return map;
            }

            // Now match only expected columns
            foreach (var expected in expectedColumns)
            {
                if (headerLookup.TryGetValue(expected, out var colNumber))
                {
                    map[expected] = colNumber;
                }               
            }

            return map;
        }
    }
}
