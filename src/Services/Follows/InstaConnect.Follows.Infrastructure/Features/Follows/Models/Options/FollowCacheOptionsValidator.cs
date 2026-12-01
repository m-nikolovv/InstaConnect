using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Follows.Infrastructure.Features.Follows.Models.Options;

public class FollowCacheOptionsValidator : AbstractValidator<FollowCacheOptions>
{
	public FollowCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
