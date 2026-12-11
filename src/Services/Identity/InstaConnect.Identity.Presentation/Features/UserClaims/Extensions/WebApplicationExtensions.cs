using InstaConnect.Identity.Presentation.Features.UserClaims.Helpers;
using InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapUserClaimHub()
		{
			var options = application.Services.GetRequiredService<UserClaimHubOptions>();

			application.MapHub<UserClaimHub>(options.HubRoute);

			return application;
		}
	}
}
