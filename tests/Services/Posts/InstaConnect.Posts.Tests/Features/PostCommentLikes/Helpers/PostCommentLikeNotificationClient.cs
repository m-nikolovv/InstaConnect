using System.Threading.Channels;

using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Posts.Tests.Features.PostCommentLikes.Helpers;

public class PostCommentLikeNotificationClient : IPostCommentLikeNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<PostCommentLikeAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<PostCommentLikeAddedNotificationRequest>();
	private readonly Channel<PostCommentLikeDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<PostCommentLikeDeletedNotificationRequest>();

	public PostCommentLikeNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<PostCommentLikeAddedNotificationRequest>(nameof(IPostCommentLikeHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
		_connection.On<PostCommentLikeDeletedNotificationRequest>(nameof(IPostCommentLikeHubClient.Deleted), request =>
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

	public async Task<PostCommentLikeAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<PostCommentLikeDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
