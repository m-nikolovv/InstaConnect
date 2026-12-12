using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Common.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Utilities;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Helpers;

namespace InstaConnect.Posts.Tests.Features.PostCommentLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentLikeEventClient CreateCommentLikeEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostCommentLikeEventClient(eventClient);
		}

		public IPostCommentLikeNotificationClient CreateCommentLikeNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostCommentLikeRoutes.Hub);

			return new PostCommentLikeNotificationClient(new NotificationClient(connection));
		}
	}
}
