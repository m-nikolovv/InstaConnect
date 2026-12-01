using System.Threading.Channels;

using InstaConnect.Identity.Presentation.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;

using Microsoft.AspNetCore.SignalR.Client;

namespace InstaConnect.Identity.Tests.Features.UserClaims.Helpers;

public class UserClaimNotificationClient : IUserClaimNotificationClient
{
	private readonly HubConnection _connection;
	private readonly Channel<UserClaimAddedNotificationRequest> _addedChannel = Channel.CreateUnbounded<UserClaimAddedNotificationRequest>();
	private readonly Channel<UserClaimDeletedNotificationRequest> _deletedChannel = Channel.CreateUnbounded<UserClaimDeletedNotificationRequest>();

	public UserClaimNotificationClient(HubConnection connection)
	{
		_connection = connection;
		_connection.On<UserClaimAddedNotificationRequest>(nameof(IUserClaimHubClient.Added), request =>
			_addedChannel.Writer.TryWrite(request));
		_connection.On<UserClaimDeletedNotificationRequest>(nameof(IUserClaimHubClient.Deleted), request =>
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

	public async Task<UserClaimAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _addedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}

	public async Task<UserClaimDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		const int Timeout = 10;

		return await _deletedChannel.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(Timeout), cancellationToken);
	}
}
