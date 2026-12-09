using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;

public class PostCommentHubOptionsValidator : AbstractValidator<PostCommentHubOptions>
{
	public PostCommentHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
