using Ardalis.Specification.EntityFrameworkCore;
using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.UpdateHero;

public sealed class UpdateHeroEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        HeroesFeature.Group(app)
            .MapPut("/{heroId:guid}", HandleAsync)
            .WithName("UpdateHero")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("Replaces a hero's name, alias and powers.")
            .WithDescription(
                "Changing the powers raises PowerLevelUpdatedEvent: once the response is sent, the hero's " +
                "team total is recalculated and the hero is pushed to GET /api/heroes/power-level-updates.");

    public static async Task<Results<Ok<HeroResponse>, ValidationProblem, ProblemHttpResult>> HandleAsync(
        Guid heroId,
        UpdateHeroRequest request,
        IValidator<UpdateHeroRequest> validator,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        var hero = await dbContext.Heroes
            .WithSpecification(HeroSpec.ById(HeroId.From(heroId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (hero is null)
            return HeroErrors.NotFound.ToProblem();

        hero.Name = request.Name;
        hero.Alias = request.Alias;
        var powers = request.Powers.Select(p => new Power(p.Name, p.PowerLevel));
        hero.UpdatePowers(powers);

        await dbContext.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(HeroResponse.FromDomain(hero));
    }
}
