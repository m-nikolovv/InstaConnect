using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Helpers;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostCommentLikeHub()
		{
			var options = application.Services.GetRequiredService<PostCommentLikeHubOptions>();

			application.MapHub<PostCommentLikeHub>(options.HubRoute);

			return application;
		}
	}
}
