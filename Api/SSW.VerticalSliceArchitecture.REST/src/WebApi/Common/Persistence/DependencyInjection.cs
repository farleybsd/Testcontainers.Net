using EntityFramework.Exceptions.SqlServer;
using SSW.VerticalSliceArchitecture.Common.Persistence.Interceptors;

namespace SSW.VerticalSliceArchitecture.Common.Persistence;

public static class DependencyInjection
{
    public const string ConnectionName = "AppDb";

    public static void AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        services.AddScoped<EntitySaveChangesInterceptor>();
        services.AddScoped<DispatchDomainEventsInterceptor>();
        services.AddSingleton(TimeProvider.System);

        var configuration = builder.Configuration;

        // A plain scoped DbContext: a REST request runs one handler, so there is no parallel
        // field resolution to guard against and no need for the factory GraphQL required.
        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            // Read when the options are built, not at startup. Aspire only supplies the
            // connection string to the api and migrations resources, and `dotnet ef migrations add`
            // boots this host without it. A missing string still fails loudly: SqlClient throws on
            // the first connection.
            options.UseSqlServer(configuration.GetConnectionString(ConnectionName));

            options.AddInterceptors(
                serviceProvider.GetRequiredService<EntitySaveChangesInterceptor>(),
                serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>());

            // Return strongly typed useful exceptions
            options.UseExceptionProcessor();
        });

        // Adds the retry policy, health check and telemetry that AddSqlServerDbContext would have
        // added, while keeping the registration above that the interceptors need.
        builder.EnrichSqlServerDbContext<ApplicationDbContext>();
    }
}
