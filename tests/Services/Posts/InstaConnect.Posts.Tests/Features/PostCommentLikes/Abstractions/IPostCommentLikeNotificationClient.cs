namespace InstaConnect.Posts.Tests.Features.PostCommentLikes.Abstractions;

public interface IPostCommentLikeNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<PostCommentLikeAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<PostCommentLikeDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
