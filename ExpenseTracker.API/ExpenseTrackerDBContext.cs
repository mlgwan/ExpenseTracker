using ExpenseTracker.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker
{
    public class ExpenseTrackerDBContext(DbContextOptions<ExpenseTrackerDBContext> options) : DbContext(options)
    {
        public DbSet<ExpenseEntity> Expenses { get; set; }
        public DbSet<ItemEntity> Items { get; set; }
        public DbSet<ItemCategoryEntity> ItemsCategories { get; set; }

    }
}
