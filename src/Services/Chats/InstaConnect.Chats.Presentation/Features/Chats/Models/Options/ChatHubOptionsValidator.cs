using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

public class ChatHubOptionsValidator : AbstractValidator<ChatHubOptions>
{
	public ChatHubOptionsValidator()
	{
		RuleFor(o => o.HubRoute)
			.NotEmptyWithMessage();
	}
}
