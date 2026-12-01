using System.Threading.Channels;

using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;
using InstaConnect.Posts.Tests.Features.Posts.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Posts.Tests.Features.Posts.Helpers;

public class PostNotificationClient : IPostNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<PostAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<PostAddedNotificationRequest>();
	private readonly Channel<PostUpdatedNotificationRequest> _updatedChannel = Channel.CreateUnbounded<PostUpdatedNotificationRequest>();
	private readonly Channel<PostDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<PostDeletedNotificationRequest>();

	public PostNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<PostAddedNotificationRequest>(nameof(IPostHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
		_connection.On<PostUpdatedNotificationRequest>(nameof(IPostHubClient.Updated), request =>
			_updatedChannel.Writer.TryWrite(request));
		_connection.On<PostDeletedNotificationRequest>(nameof(IPostHubClient.Deleted), request =>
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

	public async Task<PostAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<PostUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _updatedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<PostDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
