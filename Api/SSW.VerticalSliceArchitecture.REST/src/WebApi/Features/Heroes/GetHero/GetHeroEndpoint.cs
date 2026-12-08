using Ardalis.Specification.EntityFrameworkCore;
using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.GetHero;

public sealed class GetHeroEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        HeroesFeature.Group(app)
            .MapGet("/{heroId:guid}", HandleAsync)
            .WithName("GetHero")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("One hero by id.");

    /// <remarks>
    /// Ids cross the HTTP boundary as plain <see cref="Guid"/>s and become strongly typed here, at
    /// the edge. The route constraint already rejects anything that is not a GUID.
    /// </remarks>
    public static async Task<Results<Ok<HeroResponse>, ProblemHttpResult>> HandleAsync(
        Guid heroId,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var hero = await dbContext.Heroes
            .AsNoTracking()
            .WithSpecification(HeroSpec.ById(HeroId.From(heroId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (hero is null)
            return HeroErrors.NotFound.ToProblem();

        return TypedResults.Ok(HeroResponse.FromDomain(hero));
    }
}
