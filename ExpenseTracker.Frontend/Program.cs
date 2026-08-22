using ExpenseTracker.Frontend.Components;
using ExpenseTracker.Frontend.Services;
using ExpenseTracker.Shared.Services;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.AspNetCore.HttpOverrides;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUrl = Environment.GetEnvironmentVariable("ApiBaseUrl")
    ?? builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl must be configured");

builder.Services.AddScoped<IExpenseService, HttpExpenseService>();
builder.Services.AddScoped<IItemCategoryService, HttpItemCategoryService>();
builder.Services.AddScoped<IItemService, HttpItemService>();

builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

var ocrEndpoint = Environment.GetEnvironmentVariable("OcrEndpoint")
    ?? builder.Configuration["OcrEndpoint"]
    ?? throw new InvalidOperationException("OcrEndpoint must be configured");

builder.Services.AddScoped<IOcrService, OcrService>();

builder.Services.AddHttpClient("OcrEndpoint", client =>
{
    client.BaseAddress = new Uri(ocrEndpoint);
});

builder.Services.AddMudServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();



app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto
});

app.UsePathBase("/expensetracker");

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(
        typeof(ExpenseTracker.Frontend.UI.Components.Pages.Overview).Assembly)
    .AddInteractiveServerRenderMode();

app.Run();
