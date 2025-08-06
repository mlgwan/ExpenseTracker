using ExpenseTracker;
using ExpenseTracker.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddUserSecrets<Program>(); // Enables User Secrets
    })
    .ConfigureServices((context, services) =>
    {
        var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ExpenseTrackerContext>(options =>
            options.UseNpgsql(connectionString));
    })
    .Build();

// Resolve DbContext from DI
using var scope = host.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<ExpenseTrackerContext>();

// Tests database connection
context.Database.EnsureCreated();
var itemCat1 = new ItemCategory { Name = "Vegetables" };
var item1 = new Item { Name = "Brokkoli", Category = itemCat1 };

context.Items.Add(item1);
context.ItemsCategories.Add(itemCat1);

context.SaveChanges();

foreach (var item in context.ItemsCategories)
{
    Console.WriteLine($"Name: {item.Name}");
}
