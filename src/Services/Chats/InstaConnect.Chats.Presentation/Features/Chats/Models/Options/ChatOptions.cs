using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

public record ChatOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "ChatConfiguration";
}
