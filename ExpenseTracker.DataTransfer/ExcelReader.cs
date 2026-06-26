using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer
{
    internal static class ExcelReader
    {

        static int columnStartingIndex = 4; // Category names start at the fifth column, so index 4
        static int rowStartingIndex = 2;    // The first two rows contain no entries

        // helper to convert excel cell numbers to integers ie: AA13 -> 27 (for each row)
        private static int GetColumnIndex(string cellReference)
        {
            // Remove the number at the end of the cellReference ie: AA13 -> AA
            string columnLetters = Regex.Replace(cellReference, @"[\d]", string.Empty).ToUpper();

            int columnIndex = 0;
            foreach (char c in columnLetters)
            {
                columnIndex = (columnIndex * 26) + (c - 'A' + 1);
            }

            return columnIndex;
        }
        private static List<string> GetItemNames(Row headerRow, SharedStringTable stringTable)
        {
            var result = new List<string>();

            for (int i = columnStartingIndex; i < headerRow.ChildElements.Count; i++) 
            {
                var rawHeader = headerRow.ChildElements[i].InnerText;
                result.Add(stringTable.ElementAt(int.Parse(rawHeader)).InnerText);
            }

            return result;
        }

        private static List<decimal> GetCostEntriesPerRow(Row row, int targetColumnCount)
        {
            var result = new List<decimal>();

            // Since row will not retain all the entries (due to empty cells), we need to map the index to the value if we want to match it with the itemnames later
            var cellMap = new Dictionary<int, Cell>();
            foreach (Cell cell in row.Elements<Cell>())
            {
                if (cell.CellReference?.Value != null)
                {
                    int colIndex = GetColumnIndex(cell.CellReference.Value);
                    cellMap[colIndex] = cell;
                }
            }

            for (int col = columnStartingIndex + 1; col <= targetColumnCount; col++)
            {
                if (cellMap.TryGetValue(col, out Cell? cell))
                {
                    decimal cost;
                    if (decimal.TryParse(cell.CellValue?.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out cost))
                    {
                        result.Add(cost);
                    }
                    else
                    {
                        result.Add(0);
                    }
                }
                else
                {
                    result.Add(0);
                }
            }

            return result;
        }
        public static List<ExcelRow> GetRows(string filePath)
        {
            var result = new List<ExcelRow>();

            using (SpreadsheetDocument document = SpreadsheetDocument.Open(filePath, false))
            {
                var workbookPart = document.WorkbookPart;
                var stringTable = workbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault();    // used to look up string values in excel cells as they are not saved directly
                var sheet = workbookPart.Workbook.Sheets.Elements<Sheet>().First();

                var worksheetPart = (WorksheetPart)document.WorkbookPart!.GetPartById(sheet.Id);
                var sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();

                // Get a list of the item names
                var headerRow = (Row)sheetData.ChildElements[1];
                var itemNames = GetItemNames(headerRow, stringTable.SharedStringTable);

                var rows = sheetData.ChildElements;

                // Loop through all the rows, add the date and the mapped cost with item name to the newly created ExcelRow object
                for (int i = rowStartingIndex; i < rows.Count; i++)
                {
                    var row = (Row) rows[i];
                    var dateCell = (Cell)row.ChildElements[0];
                    var rawDateValue = dateCell.CellValue?.Text;
                    if (rawDateValue != null)
                    {
                        var newExcelRow = new ExcelRow();
                        
                        var date = DateTime.FromOADate(double.Parse(rawDateValue));
                        newExcelRow.date = date;

                        var costEntries = GetCostEntriesPerRow(row, itemNames.Count + columnStartingIndex);

                        newExcelRow.MapCostsToItems(itemNames, costEntries);

                        result.Add(newExcelRow);
                    }
                    
                }
            }

            return result;
        }
    }
}
