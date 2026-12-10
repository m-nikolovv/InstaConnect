using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Extensions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikePresentationQueryFunctionalTest : BasePostCommentLikeWebQueryTest
{
	protected IPostCommentLikeApiClient CommentLikeApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BasePostCommentLikePresentationQueryFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		CommentLikeApiClient = webApplicationFactory.CreateCommentLikeApiClient();
	}
}
