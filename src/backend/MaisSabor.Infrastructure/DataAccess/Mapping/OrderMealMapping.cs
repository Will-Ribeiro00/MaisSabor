using MaisSabor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisSabor.Infrastructure.DataAccess.Mapping;

public class OrderMealMapping : IEntityTypeConfiguration<OrderMeal>
{
    public void Configure(EntityTypeBuilder<OrderMeal> builder)
    {
        builder.ToTable("order_meal");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.OrderId).HasColumnName("order_id");

        builder.Property(x => x.Size)
            .HasColumnName("size")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Quantity).HasColumnName("quantity");
        builder.Property(x => x.BasePrice).HasColumnName("base_price");
        builder.Property(x => x.ExtraProteinPrice).HasColumnName("extra_protein_price");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");

        builder.HasOne(x => x.Order)
            .WithMany(o => o.Meals)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
