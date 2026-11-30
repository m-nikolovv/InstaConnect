using InstaConnect.Identity.Domain.Features.Users.Models.Requests;

namespace InstaConnect.Identity.Presentation.Features.Users.Abstractions;

public interface IUserHubClient
{
	public Task Updated(UserUpdatedNotificationRequest request);

	public Task Deleted(UserDeletedNotificationRequest request);
}
