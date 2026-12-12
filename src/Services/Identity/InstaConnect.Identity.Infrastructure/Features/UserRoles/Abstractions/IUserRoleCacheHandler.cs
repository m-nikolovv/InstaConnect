namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleCacheHandler
{
	public Task<UserRoleResponse?> GetByIdAsync(UserRoleId id, UserId currentUserId, CancellationToken cancellationToken);

	public Task<ICollection<UserRoleResponse>> GetByIdRangeAsync(IEnumerable<UserRoleId> ids, UserId currentUserId, CancellationToken cancellationToken);

	public Task AddAsync(UserRoleResponse response, UserId currentUserId, CancellationToken cancellationToken);

	public Task AddRangeAsync(IEnumerable<UserRoleResponse> responses, UserId currentUserId, CancellationToken cancellationToken);

	public Task DeleteAsync(UserRoleId id, CancellationToken cancellationToken);

	public Task DeleteRangeAsync(IEnumerable<UserRoleId> ids, CancellationToken cancellationToken);
}
