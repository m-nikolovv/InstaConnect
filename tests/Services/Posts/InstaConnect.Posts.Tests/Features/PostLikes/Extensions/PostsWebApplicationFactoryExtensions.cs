using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Common.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Features.PostLikes.Utilities;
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
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostLikeRoutes.Hub);

			return new PostLikeNotificationClient(new NotificationClient(connection));
		}
	}
}
