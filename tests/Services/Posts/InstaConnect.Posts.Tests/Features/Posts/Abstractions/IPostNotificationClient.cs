namespace InstaConnect.Posts.Tests.Features.Posts.Abstractions;

public interface IPostNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<PostAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<PostUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken);

	public Task<PostDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
