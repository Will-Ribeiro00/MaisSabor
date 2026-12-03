using MaisSabor.Domain.Entities;
using MaisSabor.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisSabor.Infrastructure.DataAccess.Mapping;

public class OrderMapping : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("customer_order");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.WorkDayId).HasColumnName("work_day_id");
        builder.Property(x => x.Number).HasColumnName("number");

        builder.Property(x => x.CustomerName)
            .HasColumnName("customer_name")
            .HasMaxLength(MaisSaborRuleConstants.CUSTOMER_NAME_MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(MaisSaborRuleConstants.PHONE_MAX_LENGTH);

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasMaxLength(MaisSaborRuleConstants.ADDRESS_MAX_LENGTH);

        builder.Property(x => x.Note)
            .HasColumnName("note")
            .HasMaxLength(MaisSaborRuleConstants.NOTE_MAX_LENGTH);

        builder.Property(x => x.PaymentMethod)
            .HasColumnName("payment_method")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.DeliveryFee).HasColumnName("delivery_fee");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(x => new { x.WorkDayId, x.Number }).IsUnique();

        builder.HasOne(x => x.WorkDay)
            .WithMany(w => w.Orders)
            .HasForeignKey(x => x.WorkDayId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
