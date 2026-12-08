using System.Text.Json.Serialization;
using SSW.VerticalSliceArchitecture.Common.Events;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Common.Services;
using SSW.VerticalSliceArchitecture.Host.Extensions;

namespace SSW.VerticalSliceArchitecture.Host;

public static class DependencyInjection
{
    public static void AddWebApi(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Enums travel as their names ("OnMission"), not their numbers, in both directions.
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // RFC 9457 problem details for every error response — see Common/Http/ErrorOrExtensions.
        services.AddProblemDetails();

        builder.AddCustomSwagger();
    }

    public static void AddApplication(this IHostApplicationBuilder builder)
    {
        var applicationAssembly = typeof(DependencyInjection).Assembly;
        var services = builder.Services;

        services.AddValidatorsFromAssembly(applicationAssembly, includeInternalTypes: true);
        services.AddDomainEvents(applicationAssembly);
    }
}
