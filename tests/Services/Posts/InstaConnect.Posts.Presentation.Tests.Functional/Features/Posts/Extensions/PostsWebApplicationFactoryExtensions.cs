using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Helpers;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostApiClient CreateApiClient()
		{
			return new PostApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
