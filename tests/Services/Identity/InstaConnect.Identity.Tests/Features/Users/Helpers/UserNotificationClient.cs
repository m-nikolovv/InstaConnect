using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Identity.Presentation.Features.Users.Abstractions;
using InstaConnect.Identity.Tests.Features.Users.Abstractions;

namespace InstaConnect.Identity.Tests.Features.Users.Helpers;

public class UserNotificationClient : IUserNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public UserNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<UserUpdatedNotificationRequest>(nameof(IUserHubClient.Updated))
			.On<UserDeletedNotificationRequest>(nameof(IUserHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<UserUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<UserUpdatedNotificationRequest>(cancellationToken);
	}

	public async Task<UserDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<UserDeletedNotificationRequest>(cancellationToken);
	}
}
