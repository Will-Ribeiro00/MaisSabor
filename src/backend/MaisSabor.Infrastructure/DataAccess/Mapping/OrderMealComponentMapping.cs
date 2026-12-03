using MaisSabor.Domain.Entities;
using MaisSabor.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisSabor.Infrastructure.DataAccess.Mapping;

public class OrderMealComponentMapping : IEntityTypeConfiguration<OrderMealComponent>
{
    public void Configure(EntityTypeBuilder<OrderMealComponent> builder)
    {
        builder.ToTable("order_meal_component");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.OrderMealId).HasColumnName("order_meal_id");
        builder.Property(x => x.ProductId).HasColumnName("product_id");

        builder.Property(x => x.ProductName)
            .HasColumnName("product_name")
            .HasMaxLength(MaisSaborRuleConstants.PRODUCT_NAME_MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.Category)
            .HasColumnName("category")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CreatedAt).HasColumnName("created_at");

        builder.HasOne(x => x.OrderMeal)
            .WithMany(m => m.Components)
            .HasForeignKey(x => x.OrderMealId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
            .WithMany(p => p.MealComponents)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
