using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ExpenseTracker.DataTransfer
{
    internal static class ExcelReader
    {

        static int columnStartingIndex = 4; // Category names start at the fifth column, so index 4
        static int rowStartingIndex = 2;    // The first two rows contain no entries

        private static Dictionary<string, CustomRange<int>> GetCategoryMap(List<string> categories, List<CustomRange<int>> ranges)
        {
            var result = new Dictionary<string, CustomRange<int>>();

            for (int i = 0; i < categories.Count; i++)
            {
                result.Add(categories[i], ranges[i]);
            }

            return result;
        }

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
                result.Add(LookupInStringTable(rawHeader, stringTable));
            }

            return result;
        }

        private static string LookupInStringTable(string value, SharedStringTable stringTable)
        {
            return stringTable.ElementAt(int.Parse(value)).InnerText;
        }

        private static List<(decimal, int)> GetCostEntriesPerRow(Row row, int targetColumnCount)
        {
            var result = new List<(decimal, int)>();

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
                    int position;
                    if (decimal.TryParse(cell.CellValue?.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out cost))
                    {
                        result.Add((cost, col));
                    }
                    else
                    {
                        result.Add((0, 0));
                    }
                }
                else
                {
                    result.Add((0,0));
                }
            }

            return result;
        }

        private static List<Cell> GetCellsByRange(SheetData sheetData, string columnLetter, int startIndex, int endIndex)
        {
            var result = sheetData.Elements<Row>()
            .Where(r => r.RowIndex >= startIndex && r.RowIndex <= endIndex)
            .SelectMany(r => r.Elements<Cell>())
            .Where(c =>
            {
                var reference = c.CellReference.Value; // e.g. "C18"
                var column = new string(reference.TakeWhile(char.IsLetter).ToArray());
                return column == columnLetter;
            })
            .ToList();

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

                var categoryCells = GetCellsByRange(sheetData, "C", 18, 36);
                var categories = new List<string>();
                foreach (var categoryCell in categoryCells)
                {
                    categories.Add(LookupInStringTable(categoryCell.InnerText, stringTable.SharedStringTable));
                }

                var rangeCells = GetCellsByRange(sheetData, "D", 18, 36);
                var ranges = new List<CustomRange<int>>();
                foreach (var rangeCell in rangeCells)
                {
                    var rawRange = Regex.Replace(rangeCell.InnerText, @"^SUM|\d|\(|\)|\.", string.Empty);
                    var rawBounds = rawRange.Split(':');
                    var lowerBound = GetColumnIndex(rawBounds[0]);
                    var upperBound = GetColumnIndex(rawBounds[1]);

                    var range = new CustomRange<int>();
                    range.Minimum = lowerBound;
                    range.Maximum = upperBound;

                    ranges.Add(range);
                }

                var categoryMap = GetCategoryMap(categories, ranges);

                // Loop through all the rows, add the date and the mapped ExcelExpenses to the newly created ExcelRow object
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

                        for (int j = 0; j < itemNames.Count; j++)
                        {
                            if (costEntries[j].Item1 != 0)
                            {
                                var category = categoryMap.First(c => c.Value.ContainsValue(costEntries[j].Item2)).Key;
                                newExcelRow.AddNewExcelExpense(costEntries[j].Item1, itemNames[j], category);
                            }
                        }

                        // Filter out rows with no actual expenses
                        if (newExcelRow.ExcelExpenses.Count > 0)
                        {
                            result.Add(newExcelRow);
                        }                       
                    }                    
                }
            }
            return result;
        }
    }
}
