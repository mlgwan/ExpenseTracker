using ExpenseTracker.Frontend.Services.Interfaces;

namespace ExpenseTracker.DataTransfer
{
    internal class DataTransfer
    {
        private readonly IItemService _itemService;

        public DataTransfer(IItemService itemService)
        {
            _itemService = itemService;
        }

        public async Task TransferData(string excelFilePath)
        {
            var itemsDatabase = await _itemService.GetAllAsync();

            var excelRows = ExcelReader.GetRows(excelFilePath);

            foreach (var excelRow in excelRows)
            {
        
                //var dto = new ExpenseDtoCreate();
                //await ExpenseService.CreateAsync(dto);
                //_expenses = (await ExpenseService.GetAllAsync()).ToList();
            }

        }
    }
}
