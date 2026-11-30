using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Identity.Presentation.Features.Users.Models.Options;

public class UserOptionsValidator : AbstractValidator<UserOptions>
{
	public UserOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
