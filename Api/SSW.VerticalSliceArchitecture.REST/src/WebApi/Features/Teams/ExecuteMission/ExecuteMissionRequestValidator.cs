using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.ExecuteMission;

public class ExecuteMissionRequestValidator : AbstractValidator<ExecuteMissionRequest>
{
    public ExecuteMissionRequestValidator()
    {
        RuleFor(v => v.Description)
            .NotEmpty()
            .MaximumLength(Mission.DescriptionMaxLength);
    }
}
