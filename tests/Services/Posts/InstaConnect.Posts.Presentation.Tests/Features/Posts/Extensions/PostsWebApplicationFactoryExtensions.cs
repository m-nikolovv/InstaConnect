using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Posts.Presentation.Tests.Features.Posts.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Features.Posts.Helpers;
using InstaConnect.Posts.Tests.Features.Common.Utilities;

namespace InstaConnect.Posts.Presentation.Tests.Features.Posts.Extensions;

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
