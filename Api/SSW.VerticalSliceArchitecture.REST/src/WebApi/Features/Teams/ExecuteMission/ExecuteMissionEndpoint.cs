using Ardalis.Specification.EntityFrameworkCore;
using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.ExecuteMission;

public sealed class ExecuteMissionEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        TeamsFeature.Group(app)
            .MapPost("/{teamId:guid}/missions", HandleAsync)
            .WithName("ExecuteMission")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .WithSummary("Sends an available team on a new mission.")
            .WithDescription("409 when the team is already on a mission (Team.NotAvailable) or has no heroes (Team.NoHeroes).");

    /// <remarks>
    /// The domain returns <c>ErrorOr</c>; <c>ToProblem</c> turns its conflict into a 409 with the
    /// error code in the body.
    /// </remarks>
    public static async Task<Results<Ok<TeamResponse>, ValidationProblem, ProblemHttpResult>> HandleAsync(
        Guid teamId,
        ExecuteMissionRequest request,
        IValidator<ExecuteMissionRequest> validator,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        var team = await dbContext.Teams
            .WithSpecification(TeamSpec.ById(TeamId.From(teamId)))
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
            return TeamErrors.NotFound.ToProblem();

        var result = team.ExecuteMission(request.Description);
        if (result.IsError)
            return result.ToProblem();

        await dbContext.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(TeamResponse.FromDomain(team));
    }
}
