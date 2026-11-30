using InstaConnect.Posts.Domain.Features.Posts.Models.Requests;

namespace InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

public interface IPostHubClient
{
	public Task Added(PostAddedNotificationRequest request);

	public Task Updated(PostUpdatedNotificationRequest request);

	public Task Deleted(PostDeletedNotificationRequest request);
}
