using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Posts.Domain.Features.Posts.Abstractions;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.Posts.Helpers.Authorizations;

internal class PostOwnerAuthorizationHandler : AuthorizationHandler<PostOwnerRequirement, HttpContext>
{
	private readonly IPostCommandRepository _repository;

	public PostOwnerAuthorizationHandler(IPostCommandRepository repository)
	{
		_repository = repository;
	}

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		PostOwnerRequirement requirement,
		HttpContext resource)
	{
		var id = resource.GetRouteString(requirement.IdRouteKey);
		var userId = context.User.GetId();

		if (id.IsNullOrEmptyOrWhiteSpace() || userId.IsNullOrEmptyOrWhiteSpace())
		{
			return;
		}

		var post = await _repository.GetByIdAsync(new(id!), resource.RequestAborted);

		if (post == null || !post.IsNotOwnedByUser(new(userId!)))
		{
			context.Succeed(requirement);
		}
	}
}
