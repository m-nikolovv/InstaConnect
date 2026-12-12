using System.Threading.Channels;

using InstaConnect.Identity.Presentation.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Helpers;

public class UserRoleNotificationClient : IUserRoleNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<UserRoleAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<UserRoleAddedNotificationRequest>();
	private readonly Channel<UserRoleDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<UserRoleDeletedNotificationRequest>();

	public UserRoleNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<UserRoleAddedNotificationRequest>(nameof(IUserRoleHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
		_connection.On<UserRoleDeletedNotificationRequest>(nameof(IUserRoleHubClient.Deleted), request =>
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

	public async Task<UserRoleAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<UserRoleDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
