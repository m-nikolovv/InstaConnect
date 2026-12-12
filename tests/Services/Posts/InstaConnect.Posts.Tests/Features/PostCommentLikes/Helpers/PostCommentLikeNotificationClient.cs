using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Abstractions;

namespace InstaConnect.Posts.Tests.Features.PostCommentLikes.Helpers;

public class PostCommentLikeNotificationClient : IPostCommentLikeNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public PostCommentLikeNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<PostCommentLikeAddedNotificationRequest>(nameof(IPostCommentLikeHubClient.Added))
			.On<PostCommentLikeDeletedNotificationRequest>(nameof(IPostCommentLikeHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<PostCommentLikeAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostCommentLikeAddedNotificationRequest>(cancellationToken);
	}

	public async Task<PostCommentLikeDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostCommentLikeDeletedNotificationRequest>(cancellationToken);
	}
}
