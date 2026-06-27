using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExpenseTracker.DataTransfer.Utils;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ExpenseTracker.DataTransfer
{
    internal class ExcelReader
    {
         int _columnStartingIndex;              // These two variables represent the offset in the excel file to where the actual
         int _rowStartingIndex;                 // data begins

         // The Excel File contains a crude map of categories, matching a few continous category names to ranges of columns
         string _categoryNameColumnLetter;      // The letter of the column where the names of the category map are located in Excel
         string _categoryRangeColumnLetter;     // The letter of the column where the ranges of the category map are located in Excel
         CustomRange<int> _categoryMapRange;    // The range of rows that span the category map itself
         
        public ExcelReader(IConfiguration configuration)
        {
            _columnStartingIndex = HelperMethods.GetRequiredSetting<int>("ColumnStartingIndex", configuration);
            _rowStartingIndex = HelperMethods.GetRequiredSetting<int>("RowStartingIndex", configuration);
            _categoryNameColumnLetter = HelperMethods.GetRequiredSetting<string>("CategoryNameColumnLetter", configuration); 
            _categoryRangeColumnLetter = HelperMethods.GetRequiredSetting<string>("CategoryRangeColumnLetter", configuration); ;
            _categoryMapRange = new CustomRange<int>
            {
                Minimum = HelperMethods.GetRequiredSetting<int>("CategoryMapFirstRow", configuration),
                Maximum = HelperMethods.GetRequiredSetting<int>("CategoryMapLastRow", configuration),
            };
        }
        private IReadOnlyDictionary<string, CustomRange<int>> GetCategoryMap(List<string> categories, List<CustomRange<int>> ranges)
        {
            var map = new Dictionary<string, CustomRange<int>>();

            // This assumes that the names and ranges are directly next to each other in excel and of the same size
            for (int i = 0; i < categories.Count; i++)
            {
                map.Add(categories[i], ranges[i]);
            }

            return map;
        }

        private IReadOnlyList<string> GetItemNames(Row headerRow, SharedStringTable stringTable)
        {
            var names = new List<string>();

            for (int i = _columnStartingIndex; i < headerRow.ChildElements.Count; i++) 
            {
                var rawHeader = headerRow.ChildElements[i].InnerText;
                names.Add(ExcelUtils.LookupInStringTable(rawHeader, stringTable));
            }

            return names;
        }

        private record CostEntry(decimal Cost, int Location);

        private CostEntry GetCostEntryFromPosition(int position, IReadOnlyDictionary<int, Cell> cellMap)
        {
            if (cellMap.TryGetValue(position, out Cell? cell))
            {
                decimal cost;
                if (decimal.TryParse(cell.CellValue?.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out cost))
                {
                    var entry = new CostEntry(decimal.Round(cost, 2, MidpointRounding.ToZero), position);
                    return entry;
                }
            }

            return new CostEntry(0, 0);
            
        }
        private IReadOnlyList<CostEntry> GetCostEntriesPerRow(Row row, int targetColumnCount)
        {
            var costEntries = new List<CostEntry>();

            // Since row will not retain all the entries (due to empty cells), we need to map the index to the value if we want to match it with the itemnames later
            var cellMap = ExcelUtils.MapCellsByColumn(row);

            for (int col = _columnStartingIndex + 1; col <= targetColumnCount; col++)
            {
                costEntries.Add(GetCostEntryFromPosition(col, cellMap));
            }
            return costEntries;
        }

        public IReadOnlyList<ExcelRow> GetRows(string filePath)
        {
            var result = new List<ExcelRow>();

            using (SpreadsheetDocument document = SpreadsheetDocument.Open(filePath, false))
            {
                var workbookPart = document.WorkbookPart ?? throw new FileFormatException("The Excel file is missing a workbook.");   // The root element
                var stringTable = (workbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault())?.SharedStringTable // used to look up string values in excel cells as they are not saved directly
                        ?? throw new FileFormatException("The Excel file does not have a string lookup table or is corrupted."); 
                var sheetId = (workbookPart.Workbook.Sheets)?.Elements<Sheet>().First().Id ?? throw new FileFormatException("The Excel file does not have any sheets.");
                var worksheetPart = workbookPart.GetPartById(sheetId!) as WorksheetPart; // We know the sheet exists if the code ran this far
                var sheetData = worksheetPart!.Worksheet.Elements<SheetData>().First();

                // Get a list of the item names
                var headerRow = (Row)sheetData.ChildElements[1];
                var itemNames = GetItemNames(headerRow, stringTable);

                var rows = sheetData.ChildElements;
  ;
                // Get a list of the category names
                var categoryCells = ExcelUtils.GetCellsByRange(sheetData, _categoryNameColumnLetter, _categoryMapRange);
                var categories = new List<string>();
                foreach (var categoryCell in categoryCells)
                {
                    categories.Add(ExcelUtils.LookupInStringTable(categoryCell.InnerText, stringTable));
                }

                // Get a list of the category ranges
                var rangeCells = ExcelUtils.GetCellsByRange(sheetData, _categoryRangeColumnLetter, _categoryMapRange);
                var ranges = new List<CustomRange<int>>();
                foreach (var rangeCell in rangeCells)
                {
                    // The value in a range cell will look like SUM(B47:E47), we just care about the range B:E or in numbers 2 - 5
                    var rawRange = Regex.Replace(rangeCell.InnerText, @"^SUM|\d|\(|\)|\.", string.Empty);  
                    var rawBounds = rawRange.Split(':');
                    var lowerBound = ExcelUtils.GetColumnIndex(rawBounds[0]);
                    var upperBound = ExcelUtils.GetColumnIndex(rawBounds[1]);

                    var range = new CustomRange<int> {
                        Minimum = lowerBound, 
                        Maximum = upperBound
                    };

                    if (!range.IsValid()){
                        throw new InvalidDataException("The category ranges in the excel file are invalid.");
                    }                   

                    ranges.Add(range);
                }

                // Map the category names to their respective ranges
                var categoryMap = GetCategoryMap(categories, ranges);

                // Loop through all the rows, add the date and the mapped ExcelExpenses to the newly created ExcelRow object
                for (int i = _rowStartingIndex; i < rows.Count; i++)
                {
                    var row = (Row) rows[i];
                    var dateCell = (Cell)row.ChildElements[0];
                    var rawDateValue = dateCell.CellValue?.Text;    // Excel stores dates as floating point numbers, where fractional parts represent time of day.
                    if (rawDateValue != null)
                    {
                        // Each row contains a date and a set of expenses (a cost belonging to an item belonging to an item category)
                        var newExcelRow = new ExcelRow();
                        
                        // Set the date
                        newExcelRow.date = DateTime.FromOADate(double.Parse(rawDateValue));

                        // Set the expenses
                        var costEntries = GetCostEntriesPerRow(row, itemNames.Count + _columnStartingIndex); // the cost and position for each cell in the row

                        for (int j = 0; j < itemNames.Count; j++)   // we know itemNames has no empty values, therefore it covers the entire file, so we can iterate over it
                        {
                            if (costEntries[j].Cost != 0)           // if the cell is empty, this value will be 0 and should be skipped
                            {
                                var category = categoryMap.First(c => c.Value.ContainsValue(costEntries[j].Location)).Key; // look up the position of the cell to determine its category
                                newExcelRow.AddNewExcelExpense(costEntries[j].Cost, itemNames[j], category);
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
