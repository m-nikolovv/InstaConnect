using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;
using InstaConnect.Posts.Tests.Features.PostComments.Abstractions;

namespace InstaConnect.Posts.Tests.Features.PostComments.Helpers;

public class PostCommentNotificationClient : IPostCommentNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public PostCommentNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<PostCommentAddedNotificationRequest>(nameof(IPostCommentHubClient.Added))
			.On<PostCommentUpdatedNotificationRequest>(nameof(IPostCommentHubClient.Updated))
			.On<PostCommentDeletedNotificationRequest>(nameof(IPostCommentHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<PostCommentAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostCommentAddedNotificationRequest>(cancellationToken);
	}

	public async Task<PostCommentUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostCommentUpdatedNotificationRequest>(cancellationToken);
	}

	public async Task<PostCommentDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<PostCommentDeletedNotificationRequest>(cancellationToken);
	}
}
