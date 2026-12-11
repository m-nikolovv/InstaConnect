using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;

public class UserClaimHubOptionsValidator : AbstractValidator<UserClaimHubOptions>
{
	public UserClaimHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
