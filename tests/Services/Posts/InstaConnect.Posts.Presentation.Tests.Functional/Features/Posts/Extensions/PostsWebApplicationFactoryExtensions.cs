using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Helpers;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostApiClient CreateApiClient()
		{
			return new PostApiClient(webApplicationFactory.CreateClient(), webApplicationFactory.Services.GetBaseAccessTokenGenerator());
		}
	}
}
