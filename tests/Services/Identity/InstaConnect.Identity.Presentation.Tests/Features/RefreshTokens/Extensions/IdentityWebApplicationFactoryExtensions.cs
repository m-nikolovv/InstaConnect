using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Helpers;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IRefreshTokenApiClient CreateRefreshTokenApiClient()
		{
			return new RefreshTokenApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
