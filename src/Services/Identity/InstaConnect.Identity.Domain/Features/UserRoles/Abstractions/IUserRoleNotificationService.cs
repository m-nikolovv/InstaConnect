namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleNotificationService
{
	public Task AddedAsync(UserRoleAddedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(UserRoleDeletedNotificationRequest request, CancellationToken cancellationToken);
}
