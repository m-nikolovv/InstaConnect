using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;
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
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<PostCommentHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(userId.Id, hubRoute.TrimLeadingSlash());

			return new PostCommentNotificationClient(connection);
		}
	}
}
