using System.Reflection;
using Microsoft.OpenApi;

namespace SSW.VerticalSliceArchitecture.Host.Extensions;

public static class SwaggerExt
{
    private const string DocumentName = "v1";

    public static void AddCustomSwagger(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        // Minimal APIs are described through the endpoint API explorer, not MVC's.
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(DocumentName, new OpenApiInfo
            {
                Title = "SSW Vertical Slice Architecture API",
                Version = DocumentName,
                Description = "Heroes, the teams they form, and the missions those teams take on."
            });

            // Summaries and remarks on endpoints and on the request/response records.
            options.IncludeXmlComments(Assembly.GetExecutingAssembly());

            // Request and response records are named after their slice (CreateHeroRequest,
            // UpdateHeroRequest), so the short name is unique and reads well in the UI.
            options.CustomSchemaIds(SchemaId);
        });
    }

    /// <summary><c>PagedResponse&lt;HeroResponse&gt;</c> becomes <c>PagedResponseOfHeroResponse</c>.</summary>
    private static string SchemaId(Type type)
    {
        if (!type.IsGenericType)
            return type.Name;

        var name = type.Name[..type.Name.IndexOf('`', StringComparison.Ordinal)];
        return $"{name}Of{string.Join("And", type.GetGenericArguments().Select(SchemaId))}";
    }

    /// <remarks>
    /// Served in every environment so the contract can be read wherever the API runs. Restrict it to
    /// development, or put it behind auth, if the API should not describe itself publicly.
    /// </remarks>
    public static WebApplication UseCustomSwagger(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint($"/swagger/{DocumentName}/swagger.json", "SSW VSA API v1");
            options.DocumentTitle = "SSW Vertical Slice Architecture API";
        });

        return app;
    }
}
