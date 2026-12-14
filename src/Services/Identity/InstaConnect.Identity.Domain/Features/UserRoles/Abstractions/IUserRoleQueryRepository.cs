namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleQueryRepository
{
	public Task<ICollection<UserRoleResponse>> GetAllAsync(
		UserRolesFilterQuery filter,
		UserRolesSortingQuery sorting,
		UserRolesPaginationQuery pagination,
		CurrentUserQuery current,
		CancellationToken cancellationToken);

	public Task<long> GetTotalCountAsync(
		UserRolesFilterQuery filter,
		CancellationToken cancellationToken);

	public Task<UserRoleResponse?> GetByIdAsync(
		UserRoleId id,
		CurrentUserQuery current,
		CancellationToken cancellationToken);

	public Task<bool> ExistsByIdAsync(
		UserRoleId id,
		CancellationToken cancellationToken);
}
