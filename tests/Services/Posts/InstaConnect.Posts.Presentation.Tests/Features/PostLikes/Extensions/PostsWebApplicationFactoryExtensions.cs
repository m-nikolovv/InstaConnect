using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Tests.Features.PostLikes.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Features.PostLikes.Helpers;
using InstaConnect.Posts.Tests.Features.Common.Utilities;

namespace InstaConnect.Posts.Presentation.Tests.Features.PostLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostLikeApiClient CreateLikeApiClient()
		{
			return new PostLikeApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
