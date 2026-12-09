using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Helpers;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentApiClient CreateCommentApiClient()
		{
			return new PostCommentApiClient(webApplicationFactory.CreateClient(), webApplicationFactory.Services.GetBaseAccessTokenGenerator());
		}
	}
}
