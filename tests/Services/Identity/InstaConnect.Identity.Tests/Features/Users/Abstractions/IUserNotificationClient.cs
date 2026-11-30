namespace InstaConnect.Identity.Tests.Features.Users.Abstractions;

public interface IUserNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<UserUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken);

	public Task<UserDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
