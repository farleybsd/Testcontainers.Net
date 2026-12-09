using Microsoft.Data.SqlClient;
using Respawn;
using Testcontainers.MsSql;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests;

/// <summary>
/// Shared per test class (<c>IClassFixture</c>): starts one SQL Server container, one application host
/// and applies the migrations once. Tests call <see cref="ResetDatabaseAsync"/> to start from an empty database.
/// </summary>
public sealed class MsSqlFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _msSqlContainer = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    private Respawner _respawner = null!;

    public CustomWebApplicationFactory Factory { get; private set; } = null!;

    public string ConnectionString => _msSqlContainer.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _msSqlContainer.StartAsync();

        Factory = new CustomWebApplicationFactory(ConnectionString);
        await Factory.MigrateAsync();

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = [new Respawn.Graph.Table("__EFMigrationsHistory")],
        });
    }

    public async Task ResetDatabaseAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);
    }

    public async ValueTask DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _msSqlContainer.DisposeAsync();
    }
}
