using ExpenseTracker.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker
{
    public class ExpenseTrackerContext(DbContextOptions<ExpenseTrackerContext> options) : DbContext(options)
    {
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemCategory> ItemsCategories { get; set; }

    }
}
