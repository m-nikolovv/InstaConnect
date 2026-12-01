using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;

public record PostLikeOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostLikeConfiguration";
}
