using InstaConnect.Posts.Domain.Features.PostLikes.Models.Requests;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Abstractions;

public interface IPostLikeHubClient
{
	public Task Added(PostLikeAddedNotificationRequest request);

	public Task Deleted(PostLikeDeletedNotificationRequest request);
}
