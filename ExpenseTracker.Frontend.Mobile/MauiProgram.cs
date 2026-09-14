using ExpenseTracker.API.Data;
using ExpenseTracker.Frontend.Mobile.Services;
using ExpenseTracker.Frontend.UI.Services;
using ExpenseTracker.Shared.Services;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using MudBlazor.Services;

namespace ExpenseTracker.Frontend.Mobile
{
    public static class MauiProgram
    {
        // Expenses/items/categories are stored locally (see the ExpenseTracker.Shared.Services
        // registrations below), so only OCR — which has no on-device equivalent — still needs a
        // remote HttpClient.
        private const string OcrEndpoint = "https://projects.ccl97.com/paddleocr/ocr";

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // Reuses the API's own EF Core model (ExpenseTracker.API.Data) and SQLite
            // migrations (ExpenseTracker.API.Migrations.Sqlite) against a SQLite file that
            // lives in this app's own sandboxed storage, instead of a server-hosted database.
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "expenseTracker.db");
            builder.Services.AddDbContext<ExpenseTrackerDBContext>(options =>
                options.UseSqlite(
                    $"Data Source={dbPath}",
                    x => x.MigrationsAssembly("ExpenseTracker.API.Migrations.Sqlite")));

            // Same application services ExpenseTracker.API registers for its controllers
            // (see ExpenseTracker.Shared.Services) -- registered directly, no HTTP hop,
            // no separate mobile-only copy of the business rules to maintain.
            builder.Services.AddScoped<IExpenseService, ExpenseService>();
            builder.Services.AddScoped<IItemCategoryService, ItemCategoryService>();
            builder.Services.AddScoped<IItemService, ItemService>();
            builder.Services.AddScoped<IOcrService, OcrService>();

            // Backs ScanImageModal's optional native camera hook (see INativePhotoCaptureService
            // in ExpenseTracker.Frontend.UI) with MAUI's MediaPicker. The web host never
            // registers this, so it keeps using its JS getUserMedia-based CameraCapture instead.
            builder.Services.AddScoped<INativePhotoCaptureService, NativePhotoCaptureService>();

            builder.Services.AddHttpClient("OcrEndpoint", client =>
            {
                client.BaseAddress = new Uri(OcrEndpoint);
            });

            builder.Services.AddMudServices();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ExpenseTrackerDBContext>();
                dbContext.Database.Migrate();
            }

            return app;
        }
    }
}
