namespace InstaConnect.Identity.Domain.Features.UserClaims.Abstractions;

public interface IUserClaimNotificationService
{
	public Task AddedAsync(UserClaimAddedNotificationRequest request, CancellationToken cancellationToken);

	public Task DeletedAsync(UserClaimDeletedNotificationRequest request, CancellationToken cancellationToken);
}
