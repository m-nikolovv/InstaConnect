using InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;
using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Common.Presentation.Features.Authorizations.Helpers;

internal class RolesAuthorizationHandler : AuthorizationHandler<IRolesRequirement>
{
	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		IRolesRequirement requirement)
	{
		if (context.User.HasAnyClaim(requirement.AllowedRoles))
		{
			context.Succeed(requirement);
		}
	}
}
