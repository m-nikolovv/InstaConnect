using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Abstractions;

public interface IUserRoleHubClient
{
	public Task Added(UserRoleAddedNotificationRequest request);

	public Task Deleted(UserRoleDeletedNotificationRequest request);
}
