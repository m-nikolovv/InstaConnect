namespace InstaConnect.Posts.Domain.Features.PostLikes.Abstractions;

public interface IPostLikeNotificationService
{
	public Task AddedAsync(PostLikeAddedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(PostLikeDeletedNotificationRequest request, CancellationToken cancellationToken);
}
