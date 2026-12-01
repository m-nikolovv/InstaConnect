using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Controllers.v1;

namespace InstaConnect.Posts.Presentation.Tests.Integration.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikePresentationQueryIntegrationTest : BasePostCommentLikeWebQueryTest
{
	protected PostCommentLikeQueryController Controller { get; }

	protected UserPostCommentLikeQueryController UserController { get; }

	protected BasePostCommentLikePresentationQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostCommentLikeQueryController();
		UserController = ServiceScope.GetUserPostCommentLikeQueryController();
	}
}
