using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;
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
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<PostCommentLikeHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(userId.Id, hubRoute.TrimLeadingSlash());

			return new PostCommentLikeNotificationClient(connection);
		}
	}
}
