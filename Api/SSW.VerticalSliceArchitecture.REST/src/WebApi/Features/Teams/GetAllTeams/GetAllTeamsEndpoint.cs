using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.GetAllTeams;

public sealed class GetAllTeamsEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        TeamsFeature.Group(app)
            .MapGet("/", HandleAsync)
            .WithName("GetAllTeams")
            .WithSummary("A page of teams, filtered and sorted.");

    public static async Task<Results<Ok<PagedResponse<TeamSummaryResponse>>, ValidationProblem>> HandleAsync(
        [AsParameters] GetAllTeamsRequest request,
        IValidator<GetAllTeamsRequest> validator,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        var query = Filter(dbContext.Teams.AsNoTracking(), request);
        var ordered = Sort(query, request.SortBy, request.SortDirection == SortDirection.Desc);

        var page = await ordered.ToPagedResponseAsync(request, TeamSummaryResponse.FromDomain, cancellationToken);

        return TypedResults.Ok(page);
    }

    private static IQueryable<Team> Filter(IQueryable<Team> query, GetAllTeamsRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(t => EF.Functions.Like(t.Name, LikePattern.Contains(request.Name), LikePattern.EscapeCharacter));

        if (request.Status is { } status)
            query = query.Where(t => t.Status == status);

        if (request.MinTotalPowerLevel is { } min)
            query = query.Where(t => t.TotalPowerLevel >= min);

        return query;
    }

    /// <remarks>The id is always the last key — see <c>GetAllHeroesEndpoint</c> for why.</remarks>
    private static IQueryable<Team> Sort(IQueryable<Team> query, TeamSortBy? sortBy, bool descending)
    {
        var ordered = sortBy switch
        {
            TeamSortBy.Name => descending ? query.OrderByDescending(t => t.Name) : query.OrderBy(t => t.Name),
            TeamSortBy.TotalPowerLevel => descending ? query.OrderByDescending(t => t.TotalPowerLevel) : query.OrderBy(t => t.TotalPowerLevel),
            _ => null
        };

        if (ordered is null)
            return descending ? query.OrderByDescending(t => t.Id) : query.OrderBy(t => t.Id);

        return ordered.ThenBy(t => t.Id);
    }
}
