using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Helpers;

internal class UserRoleNotificationService : IUserRoleNotificationService
{
	private readonly IHubContext<UserRoleHub, IUserRoleHubClient> _hubContext;

	public UserRoleNotificationService(IHubContext<UserRoleHub, IUserRoleHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(UserRoleAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.UserRole.Id).Added(request);
	}

	public async Task DeletedAsync(UserRoleDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.UserRole.Id).Deleted(request);
	}
}
