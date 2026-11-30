using System.Threading.Channels;

using InstaConnect.Posts.Presentation.Features.PostLikes.Abstractions;
using InstaConnect.Posts.Tests.Features.PostLikes.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Posts.Tests.Features.PostLikes.Helpers;

public class PostLikeNotificationClient : IPostLikeNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<PostLikeAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<PostLikeAddedNotificationRequest>();
	private readonly Channel<PostLikeDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<PostLikeDeletedNotificationRequest>();

	public PostLikeNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<PostLikeAddedNotificationRequest>(nameof(IPostLikeHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
		_connection.On<PostLikeDeletedNotificationRequest>(nameof(IPostLikeHubClient.Deleted), request =>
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

	public async Task<PostLikeAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<PostLikeDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
