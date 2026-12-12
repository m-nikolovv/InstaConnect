using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;
using InstaConnect.Posts.Tests.Features.Posts.Abstractions;

namespace InstaConnect.Posts.Tests.Features.Posts.Helpers;

public class PostNotificationClient : IPostNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public PostNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<PostAddedNotificationRequest>(nameof(IPostHubClient.Added))
			.On<PostUpdatedNotificationRequest>(nameof(IPostHubClient.Updated))
			.On<PostDeletedNotificationRequest>(nameof(IPostHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<PostAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostAddedNotificationRequest>(cancellationToken);
	}

	public async Task<PostUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostUpdatedNotificationRequest>(cancellationToken);
	}

	public async Task<PostDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostDeletedNotificationRequest>(cancellationToken);
	}
}
