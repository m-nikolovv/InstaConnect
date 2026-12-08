using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.Claims.Empty;

internal class EmptyApplicationClaimTransformer : IApplicationClaimTransformer
{
	public ApplicationClaims Transform(ApplicationClaims value)
	{
		return ApplicationClaims.None;
	}
}
