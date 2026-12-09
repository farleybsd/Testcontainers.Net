using System.Net;
using System.Net.Http.Json;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests.Features.Hero.CreateHero;

public sealed class CreateHeroEndpointTest : IClassFixture<MsSqlFixture>, IAsyncLifetime
{
    private readonly MsSqlFixture _fixture;
    private readonly HttpClient _httpClient;

    public CreateHeroEndpointTest(MsSqlFixture fixture)
    {
        _fixture = fixture;
        _httpClient = fixture.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = TestSettings.ApiBaseAddress,
        });
    }

    public async ValueTask InitializeAsync() => await _fixture.ResetDatabaseAsync();

    public async ValueTask DisposeAsync()
    {
        // The app publishes domain events after the response is sent; let that finish before the next test resets the database.
        await _fixture.Factory.WaitForPendingRequestsAsync();

        _httpClient.Dispose();
    }

    [Fact]
    public async Task CreateHero_WithValidRequest_ReturnsCreated()
    {
        var request = new
        {
            name = "Clark Kent",
            alias = "Superman",
            powers = new[] { new { name = "Flight", powerLevel = 9 } },
        };

        var response = await _httpClient.PostAsJsonAsync("/api/heroes", request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateHero_WithEmptyName_ReturnsBadRequest()
    {
        var request = new { name = "", alias = "Superman", powers = Array.Empty<object>() };

        var response = await _httpClient.PostAsJsonAsync("/api/heroes", request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
