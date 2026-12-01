using InstaConnect.Identity.Domain.Features.UserClaims.Models.Requests;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Abstractions;

public interface IUserClaimHubClient
{
	public Task Added(UserClaimAddedNotificationRequest request);

	public Task Deleted(UserClaimDeletedNotificationRequest request);
}
