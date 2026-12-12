using InstaConnect.Common.Tests.Features.Abstractions;
using InstaConnect.Identity.Events.Features.UserRoles;
using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Helpers;

public class UserRoleEventClient : IUserRoleEventClient
{
	private readonly IEventClient _eventClient;

	public UserRoleEventClient(IEventClient eventClient)
	{
		_eventClient = eventClient;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _eventClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _eventClient.StopAsync(cancellationToken);
	}

	public async Task<UserRoleAddedEventRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _eventClient.PublishedAsync<UserRoleAddedEventRequest>(cancellationToken);
	}

	public async Task<UserRoleDeletedEventRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _eventClient.PublishedAsync<UserRoleDeletedEventRequest>(cancellationToken);
	}
}
