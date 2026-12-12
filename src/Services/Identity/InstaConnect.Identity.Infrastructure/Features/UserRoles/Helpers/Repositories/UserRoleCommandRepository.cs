using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Repositories;

internal class UserRoleCommandRepository : IUserRoleCommandRepository
{
	private readonly IUserRoleCollection _collection;
	private readonly IUserRoleCacheHandler _cacheHandler;
	private readonly IUserRoleIncludeBuilderFactory _includeBuilderFactory;

	public UserRoleCommandRepository(
		IUserRoleCollection collection,
		IUserRoleCacheHandler cacheHandler,
		IUserRoleIncludeBuilderFactory includeBuilderFactory)
	{
		_collection = collection;
		_cacheHandler = cacheHandler;
		_includeBuilderFactory = includeBuilderFactory;
	}

	public async Task<UserRole?> GetByIdAsync(
		UserRoleId id,
		UserRoleInclude include,
		CancellationToken cancellationToken)
	{
		return await _collection
			.AggregateFluent()
			.Match(id)
			.Include(include)
			.FirstOrDefaultAsync(cancellationToken);
	}

	public async Task<UserRole?> GetByIdAsync(
		UserRoleId id,
		CancellationToken cancellationToken)
	{
		var include = _includeBuilderFactory.Create().Build();

		return await GetByIdAsync(id, include, cancellationToken);
	}

	public async Task<ICollection<UserRole>> GetByIdRangeAsync(
		IEnumerable<UserRoleId> ids,
		CancellationToken cancellationToken)
	{
		return await _collection
			.AggregateFluent()
			.Match(ids)
			.ToListAsync(cancellationToken);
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

	public async Task AddAsync(UserRole entity, CancellationToken cancellationToken)
	{
		await _collection.AddAsync(entity, cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<UserRole> entities, CancellationToken cancellationToken)
	{
		await _collection.AddRangeAsync(entities, cancellationToken);
	}

	public async Task DeleteAsync(UserRole entity, CancellationToken cancellationToken)
	{
		await _collection.DeleteAsync(entity, cancellationToken);
		await _cacheHandler.DeleteAsync(entity.Id, cancellationToken);
	}
}
