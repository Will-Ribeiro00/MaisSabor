using FluentMigrator.Runner;
using FluentMigrator.Runner.Initialization;
using MaisSabor.Domain.Repositories;
using MaisSabor.Infrastructure.DataAccess;
using MaisSabor.Infrastructure.DataAccess.Repositories;
using MaisSabor.Infrastructure.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MaisSabor.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services)
    {
        var connectionString = $"Data Source={DatabaseFilePath()}";

        AddDbContext(services, connectionString);
        AddFluentMigrator(services, connectionString);
        AddRepositories(services);
    }

    private static void AddDbContext(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<MaisSaborDbContext>(options => options.UseSqlite(connectionString));
    }

    private static void AddFluentMigrator(IServiceCollection services, string connectionString)
    {
        services.AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddSQLite()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(DatabaseMigration).Assembly).For.Migrations());

        services.Configure<RunnerOptions>(options => options.Tags = [EnvironmentTag()]);
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }

    private static string DatabaseFilePath()
    {
        #if DEBUG
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Backup", "MaisSabor");
        #else
                    var folder = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MaisSabor");
        #endif
                Directory.CreateDirectory(folder);

                return Path.Combine(folder, "maissabor.db");
    }

    private static string EnvironmentTag()
    {
        #if DEBUG
                return MigrationTags.DEVELOPMENT;
        #else
                    return MigrationTags.PRODUCTION;
        #endif
    }
}
