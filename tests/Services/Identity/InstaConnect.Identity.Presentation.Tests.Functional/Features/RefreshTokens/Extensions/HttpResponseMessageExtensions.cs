using InstaConnect.Common.Presentation.Tests.Features.Extensions;
using InstaConnect.Common.Presentation.Tests.Features.Utilities;
using InstaConnect.Identity.Presentation.Features.RefreshTokens.Utilities;
using InstaConnect.Identity.Presentation.Tests.Features.RefreshTokens.Models;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Extensions;

internal static class HttpResponseMessageExtensions
{
	extension(HttpResponseMessage httpResponseMessage)
	{
		internal RefreshTokenCookieApiResponse GetRefreshTokenCookieApiResponse()
		{
			var id = httpResponseMessage.GetCookie(RefreshTokenCookieKeys.Id);
			var value = httpResponseMessage.GetCookie(RefreshTokenCookieKeys.Value);

			if (id.IsEmpty() && value.IsEmpty())
			{
				return null;
			}

			return new(id, value);
		}
	}
}
