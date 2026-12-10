using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;
using InstaConnect.Posts.Tests.Features.PostLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostLikes.Helpers;

namespace InstaConnect.Posts.Tests.Features.PostLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostLikeEventClient CreateLikeEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostLikeEventClient(eventClient);
		}

		public IPostLikeNotificationClient CreateLikeNotificationClient(UserId userId)
		{
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<PostLikeHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(userId.Id, hubRoute.TrimLeadingSlash());

			return new PostLikeNotificationClient(connection);
		}
	}
}
