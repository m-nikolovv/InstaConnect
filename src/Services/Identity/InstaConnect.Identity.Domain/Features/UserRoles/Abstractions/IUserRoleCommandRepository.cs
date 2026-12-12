namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleCommandRepository
{
	public Task AddAsync(UserRole entity, CancellationToken cancellationToken);

	public Task AddRangeAsync(IEnumerable<UserRole> entities, CancellationToken cancellationToken);

	public Task DeleteAsync(UserRole entity, CancellationToken cancellationToken);

	public Task<UserRole?> GetByIdAsync(UserRoleId id, CancellationToken cancellationToken);

	public Task<UserRole?> GetByIdAsync(UserRoleId id, UserRoleInclude include, CancellationToken cancellationToken);

	public Task<ICollection<UserRole>> GetByIdRangeAsync(IEnumerable<UserRoleId> ids, CancellationToken cancellationToken);

	public Task<bool> ExistsByIdAsync(UserRoleId id, CancellationToken cancellationToken);
}
