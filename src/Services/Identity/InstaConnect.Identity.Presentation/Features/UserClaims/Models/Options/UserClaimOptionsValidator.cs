using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;

public class UserClaimOptionsValidator : AbstractValidator<UserClaimOptions>
{
	public UserClaimOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
