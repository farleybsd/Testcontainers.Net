using Ardalis.Specification.EntityFrameworkCore;
using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.CompleteMission;

public sealed class CompleteMissionEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        TeamsFeature.Group(app)
            .MapPost("/{teamId:guid}/missions/current/complete", HandleAsync)
            .WithName("CompleteMission")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .WithSummary("Marks the team's current mission complete.")
            .WithDescription("409 when the team is not on a mission (Team.NotOnMission).");

    public static async Task<Results<Ok<TeamResponse>, ProblemHttpResult>> HandleAsync(
        Guid teamId,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams
            .WithSpecification(TeamSpec.ById(TeamId.From(teamId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
            return TeamErrors.NotFound.ToProblem();

        var result = team.CompleteCurrentMission();
        if (result.IsError)
            return result.ToProblem();

        await dbContext.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(TeamResponse.FromDomain(team));
    }
}
