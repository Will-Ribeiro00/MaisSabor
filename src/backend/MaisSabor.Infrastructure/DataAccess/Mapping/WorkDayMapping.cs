using MaisSabor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisSabor.Infrastructure.DataAccess.Mapping;

public class WorkDayMapping : IEntityTypeConfiguration<WorkDay>
{
    public void Configure(EntityTypeBuilder<WorkDay> builder)
    {
        builder.ToTable("work_day");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.Date).HasColumnName("date");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.ClosedAt).HasColumnName("closed_at");
        builder.Property(x => x.ClosedAutomatically).HasColumnName("closed_automatically");

        builder.HasIndex(x => x.Date).IsUnique();
    }
}
