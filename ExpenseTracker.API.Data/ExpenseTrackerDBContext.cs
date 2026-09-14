using ExpenseTracker.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Data;

public class ExpenseTrackerDBContext(DbContextOptions<ExpenseTrackerDBContext> options) : DbContext(options)
{
    public DbSet<ExpenseEntity> Expenses { get; set; }
    public DbSet<ItemEntity> Items { get; set; }
    public DbSet<ItemCategoryEntity> ItemCategories { get; set; }
    public DbSet<VendorEntity> Vendors { get; set; }
    public DbSet<AddressEntity> Addresses { get; set; }

}
