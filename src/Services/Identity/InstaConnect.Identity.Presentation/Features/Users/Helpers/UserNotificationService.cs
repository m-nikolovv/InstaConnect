using InstaConnect.Identity.Domain.Features.Users.Abstractions;
using InstaConnect.Identity.Domain.Features.Users.Models.Requests;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Identity.Presentation.Features.Users.Helpers;

internal class UserNotificationService : IUserNotificationService
{
	private readonly IHubContext<UserHub, IUserHubClient> _hubContext;

	public UserNotificationService(IHubContext<UserHub, IUserHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task UpdatedAsync(UserUpdatedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.User.Id).Updated(request);
	}

	public async Task DeletedAsync(UserDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.User.Id).Deleted(request);
	}
}
