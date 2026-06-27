using ExpenseTracker.DataTransfer;
using ExpenseTracker.DataTransfer.Utils;
using ExpenseTracker.Frontend.Services;
using ExpenseTracker.Frontend.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

var apiBaseUrl = HelperMethods.GetRequiredSetting<string>("ApiBaseUrl", builder.Configuration);

builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IItemCategoryService, ItemCategoryService>();
builder.Services.AddScoped<IItemService, ItemService>();

builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});


builder.Services.AddScoped<DataTransfer>();


var app = builder.Build();
var processor = app.Services.GetRequiredService<DataTransfer>();

await processor.TransferData(builder.Configuration);

