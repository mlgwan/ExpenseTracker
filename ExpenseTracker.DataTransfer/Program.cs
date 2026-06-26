using ExpenseTracker.DataTransfer;

string filePath = "C:\\Users\\g-wan\\source\\repos\\ExpenseTracker\\ExpenseTracker.DataTransfer\\Files\\Lebensmittel_Ausgaben_2025.xlsx";

var excelRows = ExcelReader.GetRows(filePath);

foreach (var excelRow in excelRows)
{

}