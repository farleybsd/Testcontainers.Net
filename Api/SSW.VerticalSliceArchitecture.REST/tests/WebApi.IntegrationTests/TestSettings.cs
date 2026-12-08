using Microsoft.Extensions.Configuration;

namespace SSW.VerticalSliceArchitecture.IntegrationTests;

/// <summary>Settings for the test project itself, read from <c>appsettings.Tests.json</c>.</summary>
public static class TestSettings
{
    private static readonly IConfigurationRoot Configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.Tests.json", optional: false)
        .Build();

    /// <summary>
    /// Base address the test client calls. It is https because the app uses HTTPS redirection,
    /// and an http address would get a 307 on every request.
    /// </summary>
    public static Uri ApiBaseAddress =>
        new(Configuration["ApiClient:BaseAddress"]
            ?? throw new InvalidOperationException("ApiClient:BaseAddress is missing from appsettings.Tests.json."));
}
