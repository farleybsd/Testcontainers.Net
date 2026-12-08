using System.Net;
using System.Net.Http.Json;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests.Features.Hero.CreateHero;

public sealed class CreateHeroEndpointTest : IClassFixture<MsSqlTests>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _webApplicationFactory;
    private readonly HttpClient _httpClient;

    public CreateHeroEndpointTest(MsSqlTests fixture)
    {
        var clientOptions = new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = TestSettings.ApiBaseAddress,
        };

        _webApplicationFactory = new CustomWebApplicationFactory(fixture);
        _httpClient = _webApplicationFactory.CreateClient(clientOptions);
    }

    public async ValueTask InitializeAsync() => await _webApplicationFactory.MigrateAsync();

    public async ValueTask DisposeAsync()
    {
        // The app publishes domain events after the response is sent; let that finish before the host goes away.
        await _webApplicationFactory.WaitForPendingRequestsAsync();

        _httpClient.Dispose();
        await _webApplicationFactory.DisposeAsync();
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
