using System.Reflection;
using SSW.VerticalSliceArchitecture.Host;
using SSW.VerticalSliceArchitecture.Host.Extensions;

var appAssembly = Assembly.GetExecutingAssembly();
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddWebApi();
builder.AddApplication();
builder.AddInfrastructure();

builder.Services.ConfigureFeatures(builder.Configuration, appAssembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Turns unhandled exceptions and bare status codes (404 from routing, 405, ...) into
// RFC 9457 problem details, so every failure the API returns has the same shape.
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseEventualConsistencyMiddleware();

// The OpenAPI document at /swagger/v1/swagger.json and the Swagger UI at /swagger.
app.UseCustomSwagger();

// Every IEndpoint in this assembly. A new slice joins the API by existing, with no central list to edit.
app.MapEndpoints(appAssembly);

app.MapDefaultEndpoints();

app.Run();

namespace SSW.VerticalSliceArchitecture
{
    public partial class Program;
}
