using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.Posts.Helpers.Authorizations;

internal class PostRolesAuthorizationHandler : AuthorizationHandler<PostRolesRequirement>
{
	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		PostRolesRequirement requirement)
	{
		if (context.User.HasAnyClaim(requirement.AllowedRoles))
		{
			context.Succeed(requirement);
		}
	}
}
