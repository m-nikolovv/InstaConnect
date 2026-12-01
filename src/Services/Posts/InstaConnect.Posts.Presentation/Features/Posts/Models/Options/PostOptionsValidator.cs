using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

public class PostOptionsValidator : AbstractValidator<PostOptions>
{
	public PostOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
