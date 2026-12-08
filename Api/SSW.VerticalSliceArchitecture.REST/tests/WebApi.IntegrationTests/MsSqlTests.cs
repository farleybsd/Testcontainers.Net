using Testcontainers.MsSql;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests;

public sealed class MsSqlTests : IAsyncLifetime
{
    private readonly MsSqlContainer _msSqlContainer = new MsSqlBuilder().Build();

    public string ConnectionString => _msSqlContainer.GetConnectionString();

    public async ValueTask InitializeAsync() => await _msSqlContainer.StartAsync();

    public async ValueTask DisposeAsync() => await _msSqlContainer.DisposeAsync();
}
