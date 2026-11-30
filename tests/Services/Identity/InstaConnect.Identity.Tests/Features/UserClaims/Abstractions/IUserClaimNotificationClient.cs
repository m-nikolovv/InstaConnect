namespace InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;

public interface IUserClaimNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<UserClaimAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<UserClaimDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
