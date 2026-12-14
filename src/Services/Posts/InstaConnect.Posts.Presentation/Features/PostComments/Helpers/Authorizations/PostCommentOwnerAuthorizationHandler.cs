using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Posts.Domain.Features.PostComments.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Helpers.Authorizations;

internal class PostCommentOwnerAuthorizationHandler : AuthorizationHandler<IPostCommentOwnerRequirement, HttpContext>
{
	private readonly IPostCommentCommandRepository _repository;

	public PostCommentOwnerAuthorizationHandler(IPostCommentCommandRepository repository)
	{
		_repository = repository;
	}

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		IPostCommentOwnerRequirement requirement,
		HttpContext resource)
	{
		var id = resource.GetRouteString(requirement.IdRouteKey);
		var commentId = resource.GetRouteString(requirement.CommentIdRouteKey);
		var userId = context.User.GetId();

		if (id.IsNullOrEmptyOrWhiteSpace() || commentId.IsNullOrEmptyOrWhiteSpace() || userId.IsNullOrEmptyOrWhiteSpace())
		{
			context.Succeed(requirement);

			return;
		}

		var postComment = await _repository.GetByIdAsync(new(new(id!), commentId!), resource.RequestAborted);

		if (postComment == null || postComment.IsOwnedByUser(new(userId!)))
		{
			context.Succeed(requirement);
		}
	}
}
