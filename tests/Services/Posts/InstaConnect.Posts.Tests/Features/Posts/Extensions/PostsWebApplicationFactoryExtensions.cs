using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Common.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Features.Posts.Utilities;
using InstaConnect.Posts.Tests.Features.Posts.Abstractions;
using InstaConnect.Posts.Tests.Features.Posts.Helpers;

namespace InstaConnect.Posts.Tests.Features.Posts.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostEventClient(eventClient);
		}

		public IPostNotificationClient CreateNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostRoutes.Hub);

			return new PostNotificationClient(new NotificationClient(connection));
		}
	}
}
