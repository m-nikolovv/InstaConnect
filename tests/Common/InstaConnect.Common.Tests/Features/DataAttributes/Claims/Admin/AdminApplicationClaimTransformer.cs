 using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.Claims.Admin;

internal class AdminApplicationClaimTransformer : IApplicationClaimTransformer
{
	public ApplicationClaims Transform(ApplicationClaims value)
	{
		return ApplicationClaims.Admin;
	}
}
