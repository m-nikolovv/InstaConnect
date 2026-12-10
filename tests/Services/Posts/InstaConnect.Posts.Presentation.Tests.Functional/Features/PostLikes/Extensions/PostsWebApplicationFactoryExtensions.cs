using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostLikes.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostLikes.Helpers;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostLikeApiClient CreateLikeApiClient()
		{
			return new PostLikeApiClient(webApplicationFactory.CreateClient());
		}
	}
}
