using InstaConnect.Identity.Presentation.Features.Users.Helpers;
using InstaConnect.Identity.Presentation.Features.Users.Models.Options;

namespace InstaConnect.Identity.Presentation.Features.Users.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapUserHub()
		{
			var options = application.Services.GetRequiredService<UserHubOptions>();

			application.MapHub<UserHub>(options.HubRoute);

			return application;
		}
	}
}
