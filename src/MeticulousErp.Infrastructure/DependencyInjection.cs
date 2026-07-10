using MeticulousErp.Application.Interfaces;
using MeticulousErp.Infrastructure.Persistence;
using MeticulousErp.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MeticulousErp.Infrastructure;

/// <summary>Registration helpers for the infrastructure layer (EF Core, repositories, seeding).</summary>
public static class DependencyInjection
{
    /// <summary>The configuration key of the SQLite connection string.</summary>
    public const string ConnectionStringName = "DefaultConnection";

    /// <summary>Registers the database context and repository implementations.</summary>
    /// <param name="services">The service collection to add registrations to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same <paramref name="services"/> instance for chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? "Data Source=erp-demo.db";

        EnsureSqliteDirectoryExists(connectionString);

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }

    /// <summary>
    /// Creates the database (if required) and seeds demo data. Call once during application start-up.
    /// </summary>
    /// <param name="services">The application's root service provider.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task InitializeDatabaseAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DataSeeder));
        await DataSeeder.SeedAsync(context, logger, cancellationToken);
    }

    /// <summary>
    /// Ensures the directory that will contain the SQLite database file exists, so the provider can
    /// create the file on first run in Docker volumes or Azure persisted storage.
    /// </summary>
    private static void EnsureSqliteDirectoryExists(string connectionString)
    {
        var connection = new SqliteConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(connection.DataSource))
            return;

        var directory = Path.GetDirectoryName(Path.GetFullPath(connection.DataSource));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }
}
