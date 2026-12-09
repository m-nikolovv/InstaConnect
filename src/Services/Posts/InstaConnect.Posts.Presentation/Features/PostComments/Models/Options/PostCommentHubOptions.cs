using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;

public record PostCommentHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostCommentHubConfiguration";
}
