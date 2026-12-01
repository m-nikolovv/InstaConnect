using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;

public class PostCommentLikeOptionsValidator : AbstractValidator<PostCommentLikeOptions>
{
	public PostCommentLikeOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
