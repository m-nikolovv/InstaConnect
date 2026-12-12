using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Options;

public record ChatMessageHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "ChatMessageHubConfiguration";
}
