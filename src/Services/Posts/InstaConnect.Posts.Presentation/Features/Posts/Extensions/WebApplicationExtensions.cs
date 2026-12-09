using InstaConnect.Posts.Presentation.Features.Posts.Helpers;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.Posts.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostHub()
		{
			var options = application.Services.GetRequiredService<PostHubOptions>();

			application.MapHub<PostHub>(options.HubRoute);

			return application;
		}
	}
}
