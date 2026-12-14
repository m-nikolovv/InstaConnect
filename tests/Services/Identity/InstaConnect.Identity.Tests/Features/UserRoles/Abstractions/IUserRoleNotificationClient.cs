namespace InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;

public interface IUserRoleNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<UserRoleAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<UserRoleDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
