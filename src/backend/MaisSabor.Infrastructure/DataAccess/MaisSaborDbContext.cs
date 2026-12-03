using MaisSabor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaisSabor.Infrastructure.DataAccess;

public class MaisSaborDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Settings> Settings { get; set; }
    public DbSet<WorkDay> WorkDays { get; set; }
    public DbSet<WorkDayMenuItem> WorkDayMenuItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderMeal> OrderMeals { get; set; }
    public DbSet<OrderMealComponent> OrderMealComponents { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MaisSaborDbContext).Assembly);
    }
}
