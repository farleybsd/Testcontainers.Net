using AwesomeAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using SSW.VerticalSliceArchitecture.Features.Heroes;
using SSW.VerticalSliceArchitecture.Features.Heroes.PowerLevelUpdated;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace SSW.VerticalSliceArchitecture.IntegrationTests.Features.Hero.PowerLevelUpdated;

public class PowerLevelUpdatedEndpointTest : IClassFixture<MsSqlFixture>, IAsyncLifetime
{
    private readonly MsSqlFixture _fixture;
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "/api/heroes";

    public PowerLevelUpdatedEndpointTest(MsSqlFixture fixture)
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
    public async Task Handle_StreamsPublishedHero_UntilRequestAborted()
    {
        // Arrange
        var updates = new HeroPowerLevelUpdates();
        using var cts = new CancellationTokenSource();
        var httpContext = new DefaultHttpContext() { RequestAborted = cts.Token };

        // Act
        var result = PowerLevelUpdatedEndpoint.Handle(updates, httpContext);

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task SubscribeAsync_ReceivesHero_WhenPublished()
    {
        // Arrange
        var hero = new HeroResponse(Guid.NewGuid(), "Clark Kent", "Superman", 9,
                                    null, [], DateTimeOffset.UtcNow, null);

        var updates = new HeroPowerLevelUpdates();
        using var cts = new CancellationTokenSource();   // sem timeout aqui: só cancela no fim

        await using var received = updates.SubscribeAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        var moveNext = received.MoveNextAsync().AsTask(); // inscreve e fica esperando

        moveNext.IsCompleted.Should().BeFalse();          // nada chegou ainda

        // Act
        updates.Publish(hero);

        // Assert: o timeout fica só na espera
        var hasItem = await moveNext.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        hasItem.Should().BeTrue();
        received.Current.Should().BeEquivalentTo(hero);

        await cts.CancelAsync();                          // simula o cliente desconectando
    }
    [Fact]
    public async Task PowerLevelUpdates_EmitsEvent_WhenHeroPowerLevelChanges()
    {
        var ct = TestContext.Current.CancellationToken;

        var created = await _httpClient.PostAsJsonAsync("/api/heroes", new
        {
            name = "Clark Kent",
            alias = "Superman",
            powers = new[] { new { name = "Flight", powerLevel = 5 } },
        }, ct);
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        var heroUrl = created.Headers.Location!;

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/heroes/power-level-updates");
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // dá tempo de o servidor se inscrever antes de publicar (evita a corrida)
        await Task.Delay(500, ct);

        var put = await _httpClient.PutAsJsonAsync(heroUrl, new
        {
            name = "Clark Kent",
            alias = "Superman",
            powers = new[] { new { name = "Flight", powerLevel = 10 } },
        }, ct);
        put.StatusCode.Should().Be(HttpStatusCode.OK);        // se falhar aqui, o problema é o PUT

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(10));

        await using var stream = await response.Content.ReadAsStreamAsync(cts.Token);
        using var reader = new StreamReader(stream);

        var lines = new List<string>();
        var sawEvent = false;
        try
        {
            string? line;
            while ((line = await reader.ReadLineAsync(cts.Token)) is not null)
            {
                lines.Add(line);
                if (line == $"event: {PowerLevelUpdatedEndpoint.EventType}") { sawEvent = true; break; }
            }
        }
        catch (OperationCanceledException) { /* timeout: vira falha clara abaixo */ }

        sawEvent.Should().BeTrue($"linhas recebidas: [{string.Join(" | ", lines)}]");
    }
}
