namespace InstaConnect.Posts.Tests.Features.PostComments.Abstractions;

public interface IPostCommentNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<PostCommentAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<PostCommentUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken);

	public Task<PostCommentDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
