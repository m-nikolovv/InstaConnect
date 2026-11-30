using System.Threading.Channels;

using InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;
using InstaConnect.Posts.Tests.Features.PostComments.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Posts.Tests.Features.PostComments.Helpers;

public class PostCommentNotificationClient : IPostCommentNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<PostCommentAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<PostCommentAddedNotificationRequest>();
	private readonly Channel<PostCommentUpdatedNotificationRequest> _updatedChannel = Channel.CreateUnbounded<PostCommentUpdatedNotificationRequest>();
	private readonly Channel<PostCommentDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<PostCommentDeletedNotificationRequest>();

	public PostCommentNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<PostCommentAddedNotificationRequest>(nameof(IPostCommentHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
		_connection.On<PostCommentUpdatedNotificationRequest>(nameof(IPostCommentHubClient.Updated), request =>
			_updatedChannel.Writer.TryWrite(request));
		_connection.On<PostCommentDeletedNotificationRequest>(nameof(IPostCommentHubClient.Deleted), request =>
			_deletedChannel.Writer.TryWrite(request));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _connection.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _connection.StopAsync(cancellationToken);
	}

	public async Task<PostCommentAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<PostCommentUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _updatedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<PostCommentDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
