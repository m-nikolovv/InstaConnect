using System.Security.Claims;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Domain.Features.AccessTokens.Utilities;
using InstaConnect.Common.Domain.Features.Common.Extensions;

namespace InstaConnect.Common.Presentation.Features.Authorizations.Extensions;

public static class ClaimsPrincipalExtensions
{
	extension(ClaimsPrincipal claimsPrincipal)
	{
		public string? GetId()
		{
			return claimsPrincipal.FindFirstValue(DefaultClaims.Id);
		}

		public bool HasAnyRole(IEnumerable<Role> roles)
		{
			return roles.Any(role => claimsPrincipal.IsInRole(role.GetName()));
		}
	}
}
