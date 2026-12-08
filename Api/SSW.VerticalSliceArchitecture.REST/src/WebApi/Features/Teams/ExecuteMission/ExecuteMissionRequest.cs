namespace SSW.VerticalSliceArchitecture.Features.Teams.ExecuteMission;

/// <summary>The mission to send the team on. The team's id is in the route.</summary>
public sealed record ExecuteMissionRequest(string Description);
