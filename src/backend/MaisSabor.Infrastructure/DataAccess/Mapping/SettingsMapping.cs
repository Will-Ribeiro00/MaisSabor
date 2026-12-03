using MaisSabor.Domain.Entities;
using MaisSabor.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisSabor.Infrastructure.DataAccess.Mapping;

public class SettingsMapping : IEntityTypeConfiguration<Settings>
{
    public void Configure(EntityTypeBuilder<Settings> builder)
    {
        builder.ToTable("settings");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.SmallMealPrice).HasColumnName("small_meal_price");
        builder.Property(x => x.MediumMealPrice).HasColumnName("medium_meal_price");
        builder.Property(x => x.ExtraProteinPrice).HasColumnName("extra_protein_price");

        builder.Property(x => x.BackupFolder)
            .HasColumnName("backup_folder")
            .HasMaxLength(MaisSaborRuleConstants.BACKUP_FOLDER_MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.BackupCopiesToKeep).HasColumnName("backup_copies_to_keep");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
    }
}
