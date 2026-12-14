using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Identity.Presentation.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Helpers;

public class UserRoleNotificationClient : IUserRoleNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public UserRoleNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<UserRoleAddedNotificationRequest>(nameof(IUserRoleHubClient.Added))
			.On<UserRoleDeletedNotificationRequest>(nameof(IUserRoleHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<UserRoleAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<UserRoleAddedNotificationRequest>(cancellationToken);
	}

	public async Task<UserRoleDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<UserRoleDeletedNotificationRequest>(cancellationToken);
	}
}
