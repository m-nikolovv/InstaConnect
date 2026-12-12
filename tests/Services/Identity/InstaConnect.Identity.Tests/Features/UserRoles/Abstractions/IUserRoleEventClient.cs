using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;

public interface IUserRoleEventClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<UserRoleAddedEventRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<UserRoleDeletedEventRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
