using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.CreateTeam;

public sealed class CreateTeamEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        TeamsFeature.Group(app)
            .MapPost("/", HandleAsync)
            .WithName("CreateTeam")
            .WithSummary("Creates an empty team.");

    public static async Task<Results<Created<TeamResponse>, ValidationProblem>> HandleAsync(
        CreateTeamRequest request,
        IValidator<CreateTeamRequest> validator,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        var team = Team.Create(request.Name);

        dbContext.Teams.Add(team);
        await dbContext.SaveChangesAsync(cancellationToken);

        return TypedResults.Created($"{TeamsFeature.Route}/{team.Id.Value}", TeamResponse.FromDomain(team));
    }
}
