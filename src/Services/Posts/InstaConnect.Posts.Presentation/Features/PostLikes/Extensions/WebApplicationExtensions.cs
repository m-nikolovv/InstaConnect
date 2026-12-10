using InstaConnect.Posts.Presentation.Features.PostLikes.Helpers;
using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostLikeHub()
		{
			var options = application.Services.GetRequiredService<PostLikeHubOptions>();

			application.MapHub<PostLikeHub>(options.HubRoute);

			return application;
		}
	}
}
