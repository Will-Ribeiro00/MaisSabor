using MaisSabor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisSabor.Infrastructure.DataAccess.Mapping;

public class WorkDayMenuItemMapping : IEntityTypeConfiguration<WorkDayMenuItem>
{
    public void Configure(EntityTypeBuilder<WorkDayMenuItem> builder)
    {
        builder.ToTable("work_day_menu_item");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.WorkDayId).HasColumnName("work_day_id");
        builder.Property(x => x.ProductId).HasColumnName("product_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");

        builder.HasIndex(x => new { x.WorkDayId, x.ProductId }).IsUnique();

        builder.HasOne(x => x.WorkDay)
            .WithMany(w => w.MenuItems)
            .HasForeignKey(x => x.WorkDayId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
            .WithMany(p => p.MenuItems)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
