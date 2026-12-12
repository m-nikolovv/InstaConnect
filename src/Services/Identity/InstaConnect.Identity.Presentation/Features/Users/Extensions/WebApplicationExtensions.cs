using InstaConnect.Identity.Presentation.Features.Users.Helpers;
using InstaConnect.Identity.Presentation.Features.Users.Utilities;

namespace InstaConnect.Identity.Presentation.Features.Users.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapUserHub()
		{
			application.MapHub<UserHub>(UserRoutes.Hub);

			return application;
		}
	}
}
