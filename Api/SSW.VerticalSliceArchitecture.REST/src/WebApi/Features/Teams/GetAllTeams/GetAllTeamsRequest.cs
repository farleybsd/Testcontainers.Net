using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.GetAllTeams;

/// <summary>The query string of <c>GET /api/teams</c>.</summary>
/// <param name="Name">Teams whose name contains this text.</param>
/// <param name="Status">Teams in this status.</param>
/// <param name="MinTotalPowerLevel">Teams with at least this total power level.</param>
/// <param name="SortBy">The field to sort by. Unsorted requests come back in creation order.</param>
/// <param name="SortDirection">Ascending (default) or descending.</param>
/// <param name="Page">1-based page number. Defaults to 1.</param>
/// <param name="PageSize">Items per page, 1 to 50. Defaults to 10.</param>
/// <remarks>The filters and <see cref="TeamSortBy"/> are the allow-list — see <c>GetAllHeroesRequest</c>.</remarks>
public sealed record GetAllTeamsRequest(
    string? Name,
    TeamStatus? Status,
    int? MinTotalPowerLevel,
    TeamSortBy? SortBy,
    SortDirection? SortDirection,
    int? Page,
    int? PageSize) : IPagedRequest;

/// <summary>The fields a caller may sort teams by.</summary>
public enum TeamSortBy
{
    Name = 1,
    TotalPowerLevel = 2
}
