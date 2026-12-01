using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;

public class PostLikeOptionsValidator : AbstractValidator<PostLikeOptions>
{
	public PostLikeOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
