using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;

public record PostLikeHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostLikeHubConfiguration";
}
