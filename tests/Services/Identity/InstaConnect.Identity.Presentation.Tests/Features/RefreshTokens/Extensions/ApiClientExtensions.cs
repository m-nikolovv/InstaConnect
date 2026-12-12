using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Common.Presentation.Tests.Features.Utilities;
using InstaConnect.Identity.Presentation.Features.RefreshTokens.Utilities;
using InstaConnect.Identity.Presentation.Tests.Features.RefreshTokens.Models;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Extensions;

internal static class ApiClientExtensions
{
	extension(IApiClient apiClient)
	{
		internal RefreshTokenCookieApiResponse GetRefreshTokenCookieApiResponse(HttpResponseMessage response)
		{
			var id = apiClient.GetCookie(response, RefreshTokenCookieKeys.Id);
			var value = apiClient.GetCookie(response, RefreshTokenCookieKeys.Value);

			if (id.IsEmpty() && value.IsEmpty())
			{
				return null;
			}

			return new(id, value);
		}
	}
}
