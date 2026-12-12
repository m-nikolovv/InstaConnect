using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Follows.Presentation.Features.Follows.Abstractions;
using InstaConnect.Follows.Tests.Features.Follows.Abstractions;

namespace InstaConnect.Follows.Tests.Features.Follows.Helpers;

public class FollowNotificationClient : IFollowNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public FollowNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<FollowAddedNotificationRequest>(nameof(IFollowHubClient.Added))
			.On<FollowDeletedNotificationRequest>(nameof(IFollowHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<FollowAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<FollowAddedNotificationRequest>(cancellationToken);
	}

	public async Task<FollowDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<FollowDeletedNotificationRequest>(cancellationToken);
	}
}
