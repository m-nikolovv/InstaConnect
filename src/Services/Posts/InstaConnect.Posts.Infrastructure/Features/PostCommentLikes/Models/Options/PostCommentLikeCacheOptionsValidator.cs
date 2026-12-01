using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Infrastructure.Features.PostCommentLikes.Models.Options;

public class PostCommentLikeCacheOptionsValidator : AbstractValidator<PostCommentLikeCacheOptions>
{
	public PostCommentLikeCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
