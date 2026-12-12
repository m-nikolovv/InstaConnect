using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Repositories;

internal class UserRoleQueryRepository : IUserRoleQueryRepository
{
	private readonly IUserRoleCollection _collection;
	private readonly IUserRoleIncludeBuilderFactory _includeBuilderFactory;

	public UserRoleQueryRepository(
		IUserRoleCollection collection,
		IUserRoleIncludeBuilderFactory includeBuilderFactory)
	{
		_collection = collection;
		_includeBuilderFactory = includeBuilderFactory;
	}

	public async Task<ICollection<UserRoleResponse>> GetAllAsync(
		UserRolesFilterQuery filter,
		UserRolesSortingQuery sorting,
		UserRolesPaginationQuery pagination,
		CurrentUserQuery current,
		CancellationToken cancellationToken)
	{
		return await _collection
			.AggregateFluent()
			.Match(filter)
			.ProjectToResponseWithoutUser(current)
			.Sort(sorting)
			.Paginate(pagination)
			.ToListAsync(cancellationToken);
	}

	public async Task<long> GetTotalCountAsync(
		UserRolesFilterQuery filter,
		CancellationToken cancellationToken)
	{
		return await _collection
			.AggregateFluent()
			.Match(filter)
			.GetCountAsync(cancellationToken);
	}

	public async Task<UserRoleResponse?> GetByIdAsync(
		UserRoleId id,
		CurrentUserQuery current,
		CancellationToken cancellationToken)
	{
		var include = _includeBuilderFactory.Create().WithUser().Build();

		return await _collection
			.AggregateFluent()
			.Match(id)
			.Include(include)
			.ProjectToFullResponse(current)
			.FirstOrDefaultAsync(cancellationToken);
	}

	public async Task<bool> ExistsByIdAsync(
		UserRoleId id,
		CancellationToken cancellationToken)
	{
		return await _collection
			.AggregateFluent()
			.Match(id)
			.AnyAsync(cancellationToken);
	}
}
