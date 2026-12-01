using FluentValidation;

using InstaConnect.Common.Domain.Features.Validations.Extensions;

namespace InstaConnect.Chats.Infrastructure.Features.Chats.Models.Options;

public class ChatCacheOptionsValidator : AbstractValidator<ChatCacheOptions>
{
	public ChatCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
