using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Options;

public class ChatMessageHubOptionsValidator : AbstractValidator<ChatMessageHubOptions>
{
	public ChatMessageHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
