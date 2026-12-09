using InstaConnect.Posts.Presentation.Features.PostComments.Helpers;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostCommentHub()
		{
			var options = application.Services.GetRequiredService<PostCommentHubOptions>();

			application.MapHub<PostCommentHub>(options.HubRoute);

			return application;
		}
	}
}
