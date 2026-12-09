using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Extensions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Utilities;

public abstract class BasePostCommentPresentationQueryFunctionalTest : BasePostCommentWebQueryTest
{
	protected IPostCommentApiClient CommentApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BasePostCommentPresentationQueryFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		CommentApiClient = webApplicationFactory.CreateCommentApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}
