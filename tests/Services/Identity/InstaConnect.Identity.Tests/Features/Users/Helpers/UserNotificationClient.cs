using System.Threading.Channels;

using InstaConnect.Identity.Presentation.Features.Users.Abstractions;
using InstaConnect.Identity.Tests.Features.Users.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Identity.Tests.Features.Users.Helpers;

public class UserNotificationClient : IUserNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<UserUpdatedNotificationRequest> _updatedChannel = Channel.CreateUnbounded<UserUpdatedNotificationRequest>();
	private readonly Channel<UserDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<UserDeletedNotificationRequest>();

	public UserNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<UserUpdatedNotificationRequest>(nameof(IUserHubClient.Updated), request =>
			_updatedChannel.Writer.TryWrite(request));
		_connection.On<UserDeletedNotificationRequest>(nameof(IUserHubClient.Deleted), request =>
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

	public async Task<UserUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _updatedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<UserDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
