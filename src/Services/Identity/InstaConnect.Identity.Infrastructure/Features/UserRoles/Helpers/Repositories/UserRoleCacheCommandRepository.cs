using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Repositories;

internal class UserRoleCacheCommandRepository : IUserRoleCommandRepository
{
	private readonly IUserRoleCacheHandler _cacheHandler;
	private readonly IUserRoleCommandRepository _repository;

	public UserRoleCacheCommandRepository(
		IUserRoleCacheHandler cacheHandler,
		IUserRoleCommandRepository repository)
	{
		_repository = repository;
		_cacheHandler = cacheHandler;
	}

	public async Task<UserRole?> GetByIdAsync(
		UserRoleId id,
		UserRoleInclude include,
		CancellationToken cancellationToken)
	{
		return await _repository.GetByIdAsync(id, include, cancellationToken);
	}

	public async Task<UserRole?> GetByIdAsync(
		UserRoleId id,
		CancellationToken cancellationToken)
	{
		return await _repository.GetByIdAsync(id, cancellationToken);
	}

	public async Task<ICollection<UserRole>> GetByIdRangeAsync(
		IEnumerable<UserRoleId> ids,
		CancellationToken cancellationToken)
	{
		return await _repository.GetByIdRangeAsync(ids, cancellationToken);
	}

	public async Task<bool> ExistsByIdAsync(
		UserRoleId id,
		CancellationToken cancellationToken)
	{
		return await _repository.ExistsByIdAsync(id, cancellationToken);
	}

	public async Task AddAsync(UserRole entity, CancellationToken cancellationToken)
	{
		await _repository.AddAsync(entity, cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<UserRole> entities, CancellationToken cancellationToken)
	{
		await _repository.AddRangeAsync(entities, cancellationToken);
	}

	public async Task DeleteAsync(UserRole entity, CancellationToken cancellationToken)
	{
		await _repository.DeleteAsync(entity, cancellationToken);
		await _cacheHandler.DeleteAsync(entity.Id, cancellationToken);
	}
}
