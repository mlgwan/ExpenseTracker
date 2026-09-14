using ExpenseTracker.API.Data;
using ExpenseTracker.DataTransfer;
using ExpenseTracker.DataTransfer.Services;
using ExpenseTracker.DataTransfer.Utils;
using ExpenseTracker.Shared.Services;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

var apiBaseUrl = HelperMethods.GetRequiredSetting<string>("ApiBaseUrl", builder.Configuration);

builder.Services.AddScoped<IExpenseService, ExpenseApiService>();
builder.Services.AddScoped<IItemCategoryService, ItemCategoryApiService>();
builder.Services.AddScoped<IItemService, ItemApiService>();

builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});


builder.Services.AddScoped<DataTransfer>();


var app = builder.Build();
var processor = app.Services.GetRequiredService<DataTransfer>();

await processor.TransferData(builder.Configuration);

