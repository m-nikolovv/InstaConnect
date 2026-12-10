using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Helpers;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentLikeApiClient CreateCommentLikeApiClient()
		{
			return new PostCommentLikeApiClient(webApplicationFactory.CreateClient());
		}
	}
}
