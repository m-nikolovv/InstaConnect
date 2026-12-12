using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Common.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Features.PostComments.Utilities;
using InstaConnect.Posts.Tests.Features.PostComments.Abstractions;
using InstaConnect.Posts.Tests.Features.PostComments.Helpers;

namespace InstaConnect.Posts.Tests.Features.PostComments.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentEventClient CreateCommentEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostCommentEventClient(eventClient);
		}

		public IPostCommentNotificationClient CreateCommentNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostCommentRoutes.Hub);

			return new PostCommentNotificationClient(new NotificationClient(connection));
		}
	}
}
