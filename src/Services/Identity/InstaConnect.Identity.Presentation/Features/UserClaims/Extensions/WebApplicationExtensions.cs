using InstaConnect.Identity.Presentation.Features.UserClaims.Helpers;
using InstaConnect.Identity.Presentation.Features.UserClaims.Utilities;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapUserClaimHub()
		{
			application.MapHub<UserClaimHub>(UserClaimRoutes.Hub);

			return application;
		}
	}
}
