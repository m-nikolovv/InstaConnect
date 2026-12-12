using System.Collections.Concurrent;
using System.Threading.Channels;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Common.Tests.Features.Helpers;

public class NotificationClient : INotificationClient
{
	private readonly HubConnection _connection;
	private readonly ConcurrentDictionary<Type, Channel<object>> _channels;

	public NotificationClient(HubConnection connection)
	{
		_connection = connection;
		_channels = [];
	}

	public INotificationClient On<TRequest>(string methodName)
		where TRequest : class
	{
		var channel = Channel.CreateUnbounded<object>();
		_channels[typeof(TRequest)] = channel;

		_connection.On<TRequest>(methodName, request => channel.Writer.TryWrite(request));

		return this;
	}

	public async Task<TRequest> PublishedAsync<TRequest>(CancellationToken cancellationToken)
		where TRequest : class
	{
		const int Timeout = 10;

		var request = await _channels[typeof(TRequest)].Reader
			.ReadAsync(cancellationToken)
			.AsTask()
			.WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);

		return (TRequest)request;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _connection.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _connection.StopAsync(cancellationToken);
	}
}
