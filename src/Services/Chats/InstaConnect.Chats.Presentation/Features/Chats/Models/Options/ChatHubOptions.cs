using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

public record ChatHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "ChatHubConfiguration";
}
