namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleCollection
{
	public IUserRoleFluent AggregateFluent();

	public Task AddAsync(
		UserRole entity,
		CancellationToken cancellationToken);

	public Task AddRangeAsync(
		IEnumerable<UserRole> entities,
		CancellationToken cancellationToken);

	public Task DeleteAsync(
		UserRole entity,
		CancellationToken cancellationToken);

	internal Task DeleteByParentAsync(
		FilterDefinition<UserRole> filter,
		CancellationToken cancellationToken);
}
