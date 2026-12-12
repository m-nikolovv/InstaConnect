using InstaConnect.Posts.Presentation.Features.Posts.Helpers;
using InstaConnect.Posts.Presentation.Features.Posts.Utilities;

namespace InstaConnect.Posts.Presentation.Features.Posts.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostHub()
		{
			application.MapHub<PostHub>(PostRoutes.Hub);

			return application;
		}
	}
}
