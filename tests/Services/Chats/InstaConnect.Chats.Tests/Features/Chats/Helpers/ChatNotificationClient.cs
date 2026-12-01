using System.Threading.Channels;

using InstaConnect.Chats.Presentation.Features.Chats.Abstractions;
using InstaConnect.Chats.Tests.Features.Chats.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Chats.Tests.Features.Chats.Helpers;

public class ChatNotificationClient : IChatNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<ChatAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<ChatAddedNotificationRequest>();

	public ChatNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<ChatAddedNotificationRequest>(nameof(IChatHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _connection.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _connection.StopAsync(cancellationToken);
	}

	public async Task<ChatAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
