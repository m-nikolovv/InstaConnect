using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Options;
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
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<PostHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(userId.Id, hubRoute.TrimLeadingSlash());

			return new PostNotificationClient(connection);
		}
	}
}
