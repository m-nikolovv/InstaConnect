using InstaConnect.Identity.Domain.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserClaims.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Helpers;

internal class UserClaimNotificationService : IUserClaimNotificationService
{
	private readonly IHubContext<UserClaimHub, IUserClaimHubClient> _hubContext;

	public UserClaimNotificationService(IHubContext<UserClaimHub, IUserClaimHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(UserClaimAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.UserClaim.Id).Added(request);
	}

	public async Task DeletedAsync(UserClaimDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.UserClaim.Id).Deleted(request);
	}
}
