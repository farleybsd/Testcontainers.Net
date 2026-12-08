using Ardalis.Specification.EntityFrameworkCore;
using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Heroes;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.AddHeroToTeam;

public sealed class AddHeroToTeamEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        TeamsFeature.Group(app)
            .MapPost("/{teamId:guid}/heroes/{heroId:guid}", HandleAsync)
            .WithName("AddHeroToTeam")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("Adds an existing hero to an existing team.");

    /// <remarks>
    /// No request body, and so no validator: both ids are in the route, where the <c>guid</c>
    /// constraint already rejects anything malformed, and an id that matches nothing is a 404.
    /// </remarks>
    public static async Task<Results<Ok<TeamResponse>, ProblemHttpResult>> HandleAsync(
        Guid teamId,
        Guid heroId,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams
            .WithSpecification(TeamSpec.ById(TeamId.From(teamId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
            return TeamErrors.NotFound.ToProblem();

        var hero = await dbContext.Heroes
            .WithSpecification(HeroSpec.ById(HeroId.From(heroId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (hero is null)
            return HeroErrors.NotFound.ToProblem();

        team.AddHero(hero);
        await dbContext.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(TeamResponse.FromDomain(team));
    }
}
