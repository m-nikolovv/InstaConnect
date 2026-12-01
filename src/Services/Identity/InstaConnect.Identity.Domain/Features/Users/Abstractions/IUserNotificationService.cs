namespace InstaConnect.Identity.Domain.Features.Users.Abstractions;

public interface IUserNotificationService
{
	public Task UpdatedAsync(UserUpdatedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(UserDeletedNotificationRequest request, CancellationToken cancellationToken);
}
