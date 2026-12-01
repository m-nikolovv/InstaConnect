namespace InstaConnect.Posts.Domain.Features.PostComments.Abstractions;

public interface IPostCommentNotificationService
{
	public Task AddedAsync(PostCommentAddedNotificationRequest request, CancellationToken cancellationToken);

	public Task UpdatedAsync(PostCommentUpdatedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(PostCommentDeletedNotificationRequest request, CancellationToken cancellationToken);
}
