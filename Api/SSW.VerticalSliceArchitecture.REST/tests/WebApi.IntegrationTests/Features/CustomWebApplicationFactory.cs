using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SSW.VerticalSliceArchitecture.Common.Persistence;

namespace SSW.VerticalSliceArchitecture.IntegrationTests.Features;

public sealed class CustomWebApplicationFactory(MsSqlTests fixture) : WebApplicationFactory<Program>
{
    private readonly PendingRequestTracker _tracker = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // The app reads this when it builds the DbContext options, so overriding the setting
        // is enough: the interceptors and retry policy registered in AddInfrastructure stay in place.
        builder.UseSetting($"ConnectionStrings:{DependencyInjection.ConnectionName}", fixture.ConnectionString);

        builder.ConfigureServices(services => services.AddSingleton<IStartupFilter>(new TrackingStartupFilter(_tracker)));
    }

    /// <summary>Creates the schema in the container by applying the app's migrations.</summary>
    public async Task MigrateAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    /// <summary>
    /// Waits until every request has finished, including the work the app does after the response is
    /// sent (domain events are published from <c>Response.OnCompleted</c>). Without this, a test can end
    /// and dispose the host while that work is still running.
    /// </summary>
    public Task WaitForPendingRequestsAsync(CancellationToken cancellationToken = default) =>
        _tracker.WaitUntilIdleAsync(cancellationToken);

    private sealed class PendingRequestTracker
    {
        private int _pending;

        public void Started() => Interlocked.Increment(ref _pending);

        public void Finished() => Interlocked.Decrement(ref _pending);

        public async Task WaitUntilIdleAsync(CancellationToken cancellationToken)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));

            while (Volatile.Read(ref _pending) > 0)
                await Task.Delay(10, timeout.Token);
        }
    }

    /// <summary>
    /// Adds the outermost middleware. OnCompleted callbacks run last-registered-first, so the callback
    /// registered here runs after the app's own (the event publishing), marking the true end of a request.
    /// </summary>
    private sealed class TrackingStartupFilter(PendingRequestTracker tracker) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(async (context, nextMiddleware) =>
            {
                tracker.Started();
                context.Response.OnCompleted(() =>
                {
                    tracker.Finished();
                    return Task.CompletedTask;
                });

                await nextMiddleware();
            });

            next(app);
        };
    }
}
