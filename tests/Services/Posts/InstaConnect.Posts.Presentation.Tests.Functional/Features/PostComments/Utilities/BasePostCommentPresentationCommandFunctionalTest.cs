using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Abstractions;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Extensions;
using InstaConnect.Posts.Tests.Features.PostComments.Abstractions;
using InstaConnect.Posts.Tests.Features.PostComments.Extensions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Utilities;

public abstract class BasePostCommentPresentationCommandFunctionalTest : BasePostCommentWebCommandTest
{
	protected IPostCommentApiClient CommentApiClient { get; }

	protected IPostCommentEventClient CommentEventClient { get; }

	protected IPostCommentNotificationClient CommentNotificationClient { get; }

	protected BasePostCommentPresentationCommandFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		CommentApiClient = webApplicationFactory.CreateCommentApiClient();
		CommentEventClient = webApplicationFactory.CreateCommentEventClient();
		CommentNotificationClient = webApplicationFactory.CreateCommentNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await CommentEventClient.StartAsync(CancellationToken);
		await CommentNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await CommentEventClient.StopAsync(CancellationToken);
		await CommentNotificationClient.StopAsync(CancellationToken);
	}
}
