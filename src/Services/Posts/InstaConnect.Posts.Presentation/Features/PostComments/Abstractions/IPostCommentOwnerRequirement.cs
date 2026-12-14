using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;

public interface IPostCommentOwnerRequirement : IAuthorizationRequirement
{
	public string IdRouteKey { get; }

	public string CommentIdRouteKey { get; }
}
