using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

public class PostHubOptionsValidator : AbstractValidator<PostHubOptions>
{
	public PostHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
