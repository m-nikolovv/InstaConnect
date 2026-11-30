namespace InstaConnect.Posts.Tests.Features.PostLikes.Abstractions;

public interface IPostLikeNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<PostLikeAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<PostLikeDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
