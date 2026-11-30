using InstaConnect.Posts.Tests.Features.PostLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostLikes.Extensions;

namespace InstaConnect.Posts.Application.Tests.Integration.Features.PostLikes.Utilities;

public abstract class BasePostLikeApplicationCommandIntegrationTest : BasePostLikeWebCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IPostLikeEventClient LikeEventClient { get; }

	protected IPostLikeNotificationClient LikeNotificationClient { get; }

	protected BasePostLikeApplicationCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Sender = ServiceScope.GetSender();
		LikeEventClient = webApplicationFactory.CreateLikeEventClient();
		LikeNotificationClient = webApplicationFactory.CreateLikeNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await LikeEventClient.StartAsync(CancellationToken);
		await LikeNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await LikeEventClient.StopAsync(CancellationToken);
		await LikeNotificationClient.StopAsync(CancellationToken);
	}
}
