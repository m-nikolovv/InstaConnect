namespace InstaConnect.Posts.Domain.Features.Posts.Abstractions;

public interface IPostNotificationService
{
	public Task AddedAsync(PostAddedNotificationRequest request, CancellationToken cancellationToken);

	public Task UpdatedAsync(PostUpdatedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(PostDeletedNotificationRequest request, CancellationToken cancellationToken);
}
