using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Domain.Teams;

namespace SSW.VerticalSliceArchitecture.Features.Teams.GetAllTeams;

public class GetAllTeamsRequestValidator : AbstractValidator<GetAllTeamsRequest>
{
    public GetAllTeamsRequestValidator()
    {
        Include(new PagedRequestValidator());

        RuleFor(v => v.Name)
            .MaximumLength(Team.NameMaxLength);

        RuleFor(v => v.Status)
            .IsInEnum();

        RuleFor(v => v.MinTotalPowerLevel)
            .GreaterThanOrEqualTo(0);

        RuleFor(v => v.SortBy)
            .IsInEnum();
    }
}
