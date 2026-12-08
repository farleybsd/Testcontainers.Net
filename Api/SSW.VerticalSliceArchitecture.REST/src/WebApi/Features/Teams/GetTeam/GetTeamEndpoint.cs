using Ardalis.Specification.EntityFrameworkCore;
using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.GetTeam;

public sealed class GetTeamEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        TeamsFeature.Group(app)
            .MapGet("/{teamId:guid}", HandleAsync)
            .WithName("GetTeam")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("One team by id, with its heroes and missions.");

    /// <remarks>
    /// Loaded through <see cref="TeamSpec.ById"/>, which includes the heroes and missions. A plain
    /// <c>FirstOrDefaultAsync</c> would return a team whose lists are silently empty.
    /// </remarks>
    public static async Task<Results<Ok<TeamResponse>, ProblemHttpResult>> HandleAsync(
        Guid teamId,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams
            .AsNoTracking()
            .WithSpecification(TeamSpec.ById(TeamId.From(teamId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
            return TeamErrors.NotFound.ToProblem();

        return TypedResults.Ok(TeamResponse.FromDomain(team));
    }
}
