using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

public record PostHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostHubConfiguration";
}
