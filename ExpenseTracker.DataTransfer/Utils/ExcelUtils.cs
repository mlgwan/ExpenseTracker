using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer.Utils
{
    internal static class ExcelUtils
    {
        // 
        public static IReadOnlyDictionary<int, Cell> MapCellsByColumn(Row row)
        {
            var map = new Dictionary<int, Cell>();
            foreach (var cell in row.Elements<Cell>())
            {
                if (cell.CellReference?.Value is string reference)
                {
                    map[GetColumnIndex(reference)] = cell;
                }
            }
            return map;
        }

        // helper to convert excel cell numbers to integers ie: AA13 -> 27 (for each row)
        public static int GetColumnIndex(string cellReference)
        {
            // Remove the number at the end of the cellReference ie: AA13 -> AA
            string columnLetters = Regex.Replace(cellReference, @"[\d]", string.Empty).ToUpper();

            int columnIndex = 0;
            foreach (char c in columnLetters)
            {
                // Convert reference to alphabetical index ie:
                //  AA ->
                //  (((0 * 26) + ('A' - 'A' + 1)) * 26) + ('A' - 'A' + 1) =
                //  ((0 + 1) * 26) + 1 = 26 + 1
                //  = 27
                columnIndex = (columnIndex * 26) + (c - 'A' + 1);   
            }

            return columnIndex;
        }

        public static string LookupInStringTable(string value, SharedStringTable stringTable)
        {
            return stringTable.ElementAt(int.Parse(value)).InnerText;
        }

        public static List<Cell> GetCellsByRange(SheetData sheetData, string columnLetter, CustomRange<int> range)
        {
            var cells = sheetData.Elements<Row>()
            .Where(r => (r.RowIndex ?? 0) >= range.Minimum && (r.RowIndex ?? 0) <= range.Maximum)
            .SelectMany(r => r.Elements<Cell>())
            .Where(c =>
            {
                var reference = c.CellReference!.Value; // e.g. "C18"
                var column = new string(reference!.TakeWhile(char.IsLetter).ToArray());
                return column == columnLetter;
            })
            .ToList();

            return cells;
        }
    }
}
