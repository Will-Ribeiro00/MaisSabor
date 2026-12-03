using FluentMigrator;

namespace MaisSabor.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.SEED_SETTINGS, "Insert the default settings")]
public class Version0000002 : VersionBase
{
    public override void Up()
    {
        var backupFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MaisSabor", "Backups");

        Insert.IntoTable("settings").Row(new
        {
            small_meal_price = 18.00m,
            medium_meal_price = 22.00m,
            extra_protein_price = 5.00m,
            backup_folder = backupFolder,
            backup_copies_to_keep = 30,
            created_at = DateTime.Now
        });
    }
}
