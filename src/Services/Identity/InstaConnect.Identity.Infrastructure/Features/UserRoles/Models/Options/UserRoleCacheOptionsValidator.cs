using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Models.Options;

public class UserRoleCacheOptionsValidator : AbstractValidator<UserRoleCacheOptions>
{
	public UserRoleCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
