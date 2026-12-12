using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Repositories;

internal class UserRoleQueryRepository : IUserRoleQueryRepository
{
	private readonly IUserRoleCollection _collection;
	private readonly IUserRoleCacheHandler _cacheHandler;
	private readonly IUserRoleIncludeBuilderFactory _includeBuilderFactory;

	public UserRoleQueryRepository(
		IUserRoleCollection collection,
		IUserRoleCacheHandler cacheHandler,
		IUserRoleIncludeBuilderFactory includeBuilderFactory)
	{
		_collection = collection;
		_cacheHandler = cacheHandler;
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
		var cachedResponse = await _cacheHandler.GetByIdAsync(id, current.Id, cancellationToken);

		if (cachedResponse != null)
		{
			return cachedResponse;
		}

		var include = _includeBuilderFactory.Create().WithUser().Build();
		var response = await _collection
			.AggregateFluent()
			.Match(id)
			.Include(include)
			.ProjectToFullResponse(current)
			.FirstOrDefaultAsync(cancellationToken);

		if (response != null)
		{
			await _cacheHandler.AddAsync(response, current.Id, cancellationToken);
		}

		return response;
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
