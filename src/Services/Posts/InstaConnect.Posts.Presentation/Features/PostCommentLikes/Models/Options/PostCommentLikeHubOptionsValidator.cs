using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;

public class PostCommentLikeHubOptionsValidator : AbstractValidator<PostCommentLikeHubOptions>
{
	public PostCommentLikeHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
