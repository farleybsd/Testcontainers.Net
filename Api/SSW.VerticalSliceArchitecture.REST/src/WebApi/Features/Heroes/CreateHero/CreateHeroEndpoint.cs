using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.CreateHero;

public sealed class CreateHeroEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        HeroesFeature.Group(app)
            .MapPost("/", HandleAsync)
            .WithName("CreateHero")
            .WithSummary("Creates a hero and their powers.");

    /// <remarks>
    /// The typed <c>Results&lt;...&gt;</c> return is what tells Swagger every response this endpoint
    /// can give: 201 with the hero, or 400 with the fields that failed validation.
    /// </remarks>
    public static async Task<Results<Created<HeroResponse>, ValidationProblem>> HandleAsync(
        CreateHeroRequest request,
        IValidator<CreateHeroRequest> validator,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        var hero = Hero.Create(request.Name, request.Alias);
        var powers = request.Powers.Select(p => new Power(p.Name, p.PowerLevel));
        hero.UpdatePowers(powers);

        dbContext.Heroes.Add(hero);
        await dbContext.SaveChangesAsync(cancellationToken);

        return TypedResults.Created($"{HeroesFeature.Route}/{hero.Id.Value}", HeroResponse.FromDomain(hero));
    }
}
