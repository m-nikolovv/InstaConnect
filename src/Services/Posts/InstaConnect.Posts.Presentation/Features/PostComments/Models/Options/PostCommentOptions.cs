using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;

public record PostCommentOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostCommentConfiguration";
}
