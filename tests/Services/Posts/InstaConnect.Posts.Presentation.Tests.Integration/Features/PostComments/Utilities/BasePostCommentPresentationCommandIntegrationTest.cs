using InstaConnect.Posts.Presentation.Features.PostComments.Controllers.v1;
using InstaConnect.Posts.Tests.Features.PostComments.Abstractions;
using InstaConnect.Posts.Tests.Features.PostComments.Extensions;

namespace InstaConnect.Posts.Presentation.Tests.Integration.Features.PostComments.Utilities;

public abstract class BasePostCommentPresentationCommandIntegrationTest : BasePostCommentWebCommandTest
{
	protected PostCommentCommandController Controller { get; }

	protected IPostCommentEventClient CommentEventClient { get; }

	protected IPostCommentNotificationClient CommentNotificationClient { get; }

	protected BasePostCommentPresentationCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostCommentCommandController();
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
