using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

public class ChatOptionsValidator : AbstractValidator<ChatOptions>
{
	public ChatOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
