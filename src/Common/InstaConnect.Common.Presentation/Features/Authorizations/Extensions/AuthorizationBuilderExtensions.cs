using InstaConnect.Common.Domain.Features.AccessTokens.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Common.Presentation.Features.Authorizations.Extensions;

public static class AuthorizationBuilderExtensions
{
	extension(AuthorizationBuilder authorizationBuilder)
	{
		public AuthorizationBuilder AddRequirementPolicy(string name, params ICollection<IAuthorizationRequirement> requirements)
		{
			return authorizationBuilder.AddPolicy(name, policy => policy
				.RequireAuthenticatedUser()
				.RequireClaim(DefaultClaims.Id)
				.AddRequirements([.. requirements]));
		}
	}
}
