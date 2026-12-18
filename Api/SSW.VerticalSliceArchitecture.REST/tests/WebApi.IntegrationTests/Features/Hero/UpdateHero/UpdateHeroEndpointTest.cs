using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using SSW.VerticalSliceArchitecture.Domain.Heroes;
using SSW.VerticalSliceArchitecture.Features.Heroes.UpdateHero;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests.Features.Hero.UpdateHero;

public class UpdateHeroEndpointTest : IClassFixture<MsSqlFixture>, IAsyncLifetime
{
    private readonly MsSqlFixture _fixture;
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "/api/heroes";

    public UpdateHeroEndpointTest(MsSqlFixture fixture)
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
    public async Task UpdateHero_ReturnsNotFound_WhenHeroDoesNotExist()
    {
        // Arrange 
        var heroId = Guid.NewGuid();
        var request = new UpdateHeroRequest("Updated Name","Updated Alias",[new UpdateHeroPowerRequest("Updated Power", 5)]);

        // Act
        var response = await _httpClient.PutAsync($"{_baseUrl}/{heroId}", JsonContent.Create(request), TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("", "Superman", 5)]       // nome vazio
    [InlineData("Clark", "", 5)]          // alias vazio
    [InlineData("Clark", "Superman", 0)]  // power level abaixo do mínimo
    [InlineData("Clark", "Superman", 11)] // power level acima do máximo

    public async Task UpdateHero_WithEmptyName_ReturnsBadRequest(string name, string alias, int powerLevel)
    {
        var request = new
        {
            Name = name,
            Alias = alias,
            Powers = new[]
            {
                new UpdateHeroPowerRequest("Updated Power", powerLevel)
            }
        };
        var response = await _httpClient.PutAsJsonAsync(
      $"/api/heroes/{Guid.NewGuid()}", request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

    }

    [Fact]
    public async Task UpdateHero_WithValidRequest_ReturnsOk()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var created = await _httpClient.PostAsJsonAsync("/api/heroes", new
        {
            name = "Clark Kent",
            alias = "Superman",
            powers = new[] { new { name = "Flight", powerLevel = 5 } },
        }, ct);

        created.StatusCode.Should().Be(HttpStatusCode.Created);

        var heroUrl = created.Headers.Location!;

        // Corpo novo, com valores diferentes dos originais
        var updateRequest = new
        {
            name = "Kal-El",
            alias = "Man of Steel",
            powers = new[]
            {
            new { name = "Strength", powerLevel = 8 },
            new { name = "Speed",    powerLevel = 6 },
        },
        };

        // Act
        var response = await _httpClient.PutAsJsonAsync(heroUrl, updateRequest, ct);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var hero = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        hero.GetProperty("name").GetString().Should().Be("Kal-El");
        hero.GetProperty("alias").GetString().Should().Be("Man of Steel");
        hero.GetProperty("powerLevel").GetInt32().Should().Be(14);          // 8 + 6: o herói soma os powers
        hero.GetProperty("powers").GetArrayLength().Should().Be(2);         // os antigos foram substituídos
    }

}

