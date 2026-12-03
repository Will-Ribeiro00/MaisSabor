using FluentMigrator;
using FluentMigrator.Builders.Create.Table;

namespace MaisSabor.Infrastructure.Migrations.Versions;

public abstract class VersionBase : ForwardOnlyMigration
{
    protected ICreateTableColumnOptionOrWithColumnSyntax CreateTable(string table)
    {
        return Create.Table(table)
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("created_at").AsDateTime().NotNullable();
    }
}
