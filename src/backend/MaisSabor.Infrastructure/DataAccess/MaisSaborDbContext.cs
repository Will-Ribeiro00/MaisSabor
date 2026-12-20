using MaisSabor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaisSabor.Infrastructure.DataAccess;

public class MaisSaborDbContext(DbContextOptions options) : DbContext(options)
{
    private const string CREATED_AT_PROPERTY = "CreatedAt";

    public DbSet<Product> Products { get; set; }
    public DbSet<Settings> Settings { get; set; }
    public DbSet<WorkDay> WorkDays { get; set; }
    public DbSet<WorkDayMenuItem> WorkDayMenuItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderMeal> OrderMeals { get; set; }
    public DbSet<OrderMealComponent> OrderMealComponents { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        SetCreatedAt();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        SetCreatedAt();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MaisSaborDbContext).Assembly);
    }

    private void SetCreatedAt()
    {
        var now = DateTime.Now;

        var addedEntries = ChangeTracker.Entries().Where(entry => entry.State == EntityState.Added);

        foreach (var entry in addedEntries)
        {
            if (entry.Metadata.FindProperty(CREATED_AT_PROPERTY) is not null)
                entry.Property(CREATED_AT_PROPERTY).CurrentValue = now;
        }
    }
}
