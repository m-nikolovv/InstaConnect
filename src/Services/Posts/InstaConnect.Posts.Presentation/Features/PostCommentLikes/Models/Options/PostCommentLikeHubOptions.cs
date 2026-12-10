using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;

public record PostCommentLikeHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostCommentLikeHubConfiguration";
}
