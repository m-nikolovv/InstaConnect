using Microsoft.AspNetCore.Routing;

namespace InstaConnect.Common.Presentation.Features.Authorizations.Extensions;

public static class HttpContextExtensions
{
	extension(HttpContext httpContext)
	{
		public string? GetRouteString(string key)
		{
			return httpContext.GetRouteValue(key)?.ToString();
		}
	}
}
