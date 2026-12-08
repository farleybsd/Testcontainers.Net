using SSW.VerticalSliceArchitecture.Domain.Teams;
using SSW.VerticalSliceArchitecture.Features.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Teams;

/// <summary>A team of heroes, and the missions they have taken on.</summary>
/// <remarks>
/// The full shape, returned by the endpoints that act on one team. It must be built from a team
/// loaded with <see cref="TeamSpec.ById"/>: nothing else includes the heroes and missions, and
/// without them the lists would come back empty, which a client reads as "no heroes".
/// </remarks>
public sealed record TeamResponse(
    Guid Id,
    string Name,
    int TotalPowerLevel,
    TeamStatus Status,
    IReadOnlyList<HeroResponse> Heroes,
    IReadOnlyList<MissionResponse> Missions,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static TeamResponse FromDomain(Team team)
    {
        ThrowIfNull(team);

        return new TeamResponse(
            team.Id.Value,
            team.Name,
            team.TotalPowerLevel,
            team.Status,
            team.Heroes.OrderBy(h => h.Name, StringComparer.Ordinal).Select(HeroResponse.FromDomain).ToList(),
            team.Missions.Select(MissionResponse.FromDomain).ToList(),
            team.CreatedAt,
            team.UpdatedAt);
    }
}

/// <summary>A team without its heroes and missions, as listed by <c>GET /api/teams</c>.</summary>
/// <remarks>Lists stay one query: <c>GET /api/teams/{teamId}</c> has the heroes and missions.</remarks>
public sealed record TeamSummaryResponse(
    Guid Id,
    string Name,
    int TotalPowerLevel,
    TeamStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static TeamSummaryResponse FromDomain(Team team)
    {
        ThrowIfNull(team);

        return new TeamSummaryResponse(
            team.Id.Value,
            team.Name,
            team.TotalPowerLevel,
            team.Status,
            team.CreatedAt,
            team.UpdatedAt);
    }
}

/// <summary>A mission a team has taken on.</summary>
public sealed record MissionResponse(
    Guid Id,
    string Description,
    MissionStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static MissionResponse FromDomain(Mission mission)
    {
        ThrowIfNull(mission);

        return new MissionResponse(
            mission.Id.Value,
            mission.Description,
            mission.Status,
            mission.CreatedAt,
            mission.UpdatedAt);
    }
}
