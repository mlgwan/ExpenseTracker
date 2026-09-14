using ExpenseTracker.API.Data;
using ExpenseTracker.API.Filters;
using ExpenseTracker.Shared.Services;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application services (ExpenseTracker.Shared.Services): the controllers below are thin HTTP
// adapters over these -- the same implementations ExpenseTracker.Frontend.Mobile registers
// directly (see MauiProgram.cs) against its local SQLite database, so the business rules only
// exist in one place.
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IItemCategoryService, ItemCategoryService>();

var provider =
    builder.Configuration["provider"] // for the migration scrpt Add-Migration.ps1
    ?? builder.Configuration["DatabaseProvider"] 
    ?? throw new InvalidOperationException("DatabaseProvider must be configured");
var connectionString =
    Environment.GetEnvironmentVariable($"ConnectionStrings__Default{provider}Connection")
    ?? builder.Configuration.GetConnectionString($"Default{provider}Connection")
    ?? throw new InvalidOperationException("DefaultConnection must be configured");

builder.Services.AddDbContext<ExpenseTrackerDBContext>(options =>
{
    switch (provider)
    {

        case "Postgres":
            options.UseNpgsql(
            connectionString,
            x => x.MigrationsAssembly("ExpenseTracker.API.Migrations.Postgres"));
            break;

        case "SqlServer":
            options.UseSqlServer(
                connectionString,
                x => x.MigrationsAssembly("ExpenseTracker.API.Migrations.SqlServer"));
            break;

        case "Sqlite":
            options.UseSqlite(
                connectionString,
                x => x.MigrationsAssembly("ExpenseTracker.API.Migrations.Sqlite"));
            break;

        default:
            throw new InvalidOperationException("Unknown database provider.");
    }
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
