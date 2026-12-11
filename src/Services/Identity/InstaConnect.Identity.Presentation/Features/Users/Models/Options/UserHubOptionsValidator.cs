using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Identity.Presentation.Features.Users.Models.Options;

public class UserHubOptionsValidator : AbstractValidator<UserHubOptions>
{
	public UserHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
