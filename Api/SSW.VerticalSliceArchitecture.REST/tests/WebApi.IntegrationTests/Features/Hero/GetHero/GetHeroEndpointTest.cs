using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests.Features.Hero.GetHero;

public sealed class GetHeroEndpointTest : IClassFixture<MsSqlFixture>, IAsyncLifetime
{
    private readonly MsSqlFixture _fixture;
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "/api/heroes";

    public GetHeroEndpointTest(MsSqlFixture fixture)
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
        await _fixture.Factory.WaitForPendingRequestsAsync();
        _httpClient.Dispose();
    }

    [Fact]
    public async Task GetHero_ReturnsNotFound_WhenHeroDoesNotExist()
    {
        // Arrange
        var heroId = Guid.NewGuid();
        // Act
        var response = await _httpClient.GetAsync($"{_baseUrl}/{heroId}", TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetHero_ReturnsOk_WhenHeroExists()
    {
        // Arrange Cria o Heroi pela Api
        var creacteRequest = new
        {
            name = "Clark Kent",
            alias = "Superman",
            powers = new[] { new { name = "Flight", powerLevel = 9 } },
        };

        var createResponse = await _httpClient.PostAsJsonAsync(_baseUrl,creacteRequest, TestContext.Current.CancellationToken);
        createResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var location = createResponse.Headers.Location;
        location.Should().NotBeNull();

        // Act
        var response = await _httpClient.GetAsync(location, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

        var hero = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        hero.GetProperty("name").GetString().Should().Be("Clark Kent");
        hero.GetProperty("alias").GetString().Should().Be("Superman");

    }
}
