using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;

public class PostCommentOptionsValidator : AbstractValidator<PostCommentOptions>
{
	public PostCommentOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
