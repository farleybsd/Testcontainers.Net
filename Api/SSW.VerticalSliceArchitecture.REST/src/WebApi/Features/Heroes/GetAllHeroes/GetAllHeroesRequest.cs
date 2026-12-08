using SSW.VerticalSliceArchitecture.Common.Http;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.GetAllHeroes;

/// <summary>The query string of <c>GET /api/heroes</c>.</summary>
/// <param name="Name">Heroes whose name contains this text.</param>
/// <param name="Alias">Heroes whose alias contains this text.</param>
/// <param name="MinPowerLevel">Heroes with at least this power level.</param>
/// <param name="MaxPowerLevel">Heroes with at most this power level.</param>
/// <param name="SortBy">The field to sort by. Unsorted requests come back in creation order.</param>
/// <param name="SortDirection">Ascending (default) or descending.</param>
/// <param name="Page">1-based page number. Defaults to 1.</param>
/// <param name="PageSize">Items per page, 1 to 50. Defaults to 10.</param>
/// <remarks>
/// The filters and <see cref="HeroSortBy"/> are the allow-list: a caller can filter and sort by
/// these fields and no others, so the audit columns stay private and no query lands on an
/// unindexed column by accident.
/// </remarks>
public sealed record GetAllHeroesRequest(
    string? Name,
    string? Alias,
    int? MinPowerLevel,
    int? MaxPowerLevel,
    HeroSortBy? SortBy,
    SortDirection? SortDirection,
    int? Page,
    int? PageSize) : IPagedRequest;

/// <summary>The fields a caller may sort heroes by.</summary>
public enum HeroSortBy
{
    Name = 1,
    Alias = 2,
    PowerLevel = 3
}
