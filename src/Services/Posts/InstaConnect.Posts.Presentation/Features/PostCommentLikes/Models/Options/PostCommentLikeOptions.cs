using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;

public record PostCommentLikeOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostCommentLikeConfiguration";
}
