using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.GetAllHeroes;

public sealed class GetAllHeroesEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        HeroesFeature.Group(app)
            .MapGet("/", HandleAsync)
            .WithName("GetAllHeroes")
            .WithSummary("A page of heroes, filtered and sorted.");

    /// <remarks>
    /// Filter, then sort, then page — in that order, so the page is cut from the filtered and
    /// ordered set rather than filtered after the fact.
    /// </remarks>
    public static async Task<Results<Ok<PagedResponse<HeroResponse>>, ValidationProblem>> HandleAsync(
        [AsParameters] GetAllHeroesRequest request,
        IValidator<GetAllHeroesRequest> validator,
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        var query = Filter(dbContext.Heroes.AsNoTracking(), request);
        var ordered = Sort(query, request.SortBy, request.SortDirection == SortDirection.Desc);

        var page = await ordered.ToPagedResponseAsync(request, HeroResponse.FromDomain, cancellationToken);

        return TypedResults.Ok(page);
    }

    private static IQueryable<Hero> Filter(IQueryable<Hero> query, GetAllHeroesRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(h => EF.Functions.Like(h.Name, LikePattern.Contains(request.Name), LikePattern.EscapeCharacter));

        if (!string.IsNullOrWhiteSpace(request.Alias))
            query = query.Where(h => EF.Functions.Like(h.Alias, LikePattern.Contains(request.Alias), LikePattern.EscapeCharacter));

        if (request.MinPowerLevel is { } min)
            query = query.Where(h => h.PowerLevel >= min);

        if (request.MaxPowerLevel is { } max)
            query = query.Where(h => h.PowerLevel <= max);

        return query;
    }

    /// <remarks>
    /// The id is always the last key. Ids are version 7 GUIDs, so it doubles as creation order for an
    /// unsorted request, and it makes ties deterministic — without it two heroes with the same power
    /// level can swap places between pages, and a client paging through sees one twice.
    /// </remarks>
    private static IQueryable<Hero> Sort(IQueryable<Hero> query, HeroSortBy? sortBy, bool descending)
    {
        var ordered = sortBy switch
        {
            HeroSortBy.Name => descending ? query.OrderByDescending(h => h.Name) : query.OrderBy(h => h.Name),
            HeroSortBy.Alias => descending ? query.OrderByDescending(h => h.Alias) : query.OrderBy(h => h.Alias),
            HeroSortBy.PowerLevel => descending ? query.OrderByDescending(h => h.PowerLevel) : query.OrderBy(h => h.PowerLevel),
            _ => null
        };

        if (ordered is null)
            return descending ? query.OrderByDescending(h => h.Id) : query.OrderBy(h => h.Id);

        return ordered.ThenBy(h => h.Id);
    }
}
