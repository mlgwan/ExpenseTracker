using ExpenseTracker.DataTransfer.Utils;
using ExpenseTracker.Frontend.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ExpenseTracker.DataTransfer
{
    internal class DataTransfer
    {
        private readonly IItemService _itemService;

        public DataTransfer(IItemService itemService)
        {
            _itemService = itemService;
        }
        public async Task TransferData(IConfiguration configuration)
        {
            var itemsDatabase = await _itemService.GetAllAsync();
            var excelFilePath = HelperMethods.GetRequiredSetting<string>("ExcelFilePath", configuration);

            var excelReader = new ExcelReader(configuration);

            var excelRows = excelReader.GetRows(excelFilePath);

            foreach (var excelRow in excelRows)
            {
        
                //var dto = new ExpenseDtoCreate();
                //await ExpenseService.CreateAsync(dto);
                //_expenses = (await ExpenseService.GetAllAsync()).ToList();
            }

        }
    }
}
