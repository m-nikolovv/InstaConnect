namespace InstaConnect.Posts.Domain.Features.PostCommentLikes.Abstractions;

public interface IPostCommentLikeNotificationService
{
	public Task AddedAsync(PostCommentLikeAddedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(PostCommentLikeDeletedNotificationRequest request, CancellationToken cancellationToken);
}
