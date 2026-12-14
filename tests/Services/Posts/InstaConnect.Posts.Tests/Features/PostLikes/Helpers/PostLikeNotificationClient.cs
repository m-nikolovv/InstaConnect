using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostLikes.Abstractions;

namespace InstaConnect.Posts.Tests.Features.PostLikes.Helpers;

public class PostLikeNotificationClient : IPostLikeNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public PostLikeNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<PostLikeAddedNotificationRequest>(nameof(IPostLikeHubClient.Added))
			.On<PostLikeDeletedNotificationRequest>(nameof(IPostLikeHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<PostLikeAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostLikeAddedNotificationRequest>(cancellationToken);
	}

	public async Task<PostLikeDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostLikeDeletedNotificationRequest>(cancellationToken);
	}
}
