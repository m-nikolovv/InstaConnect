using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;

public class PostLikeHubOptionsValidator : AbstractValidator<PostLikeHubOptions>
{
	public PostLikeHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
