using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Follows.Presentation.Features.Follows.Models.Options;

public class FollowHubOptionsValidator : AbstractValidator<FollowHubOptions>
{
	public FollowHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
