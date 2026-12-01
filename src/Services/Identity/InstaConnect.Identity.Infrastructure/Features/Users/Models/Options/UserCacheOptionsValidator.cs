using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Identity.Infrastructure.Features.Users.Models.Options;

public class UserCacheOptionsValidator : AbstractValidator<UserCacheOptions>
{
	public UserCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
