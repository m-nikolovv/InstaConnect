using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Repositories;

internal class UserRoleCacheQueryRepository : IUserRoleQueryRepository
{
	private readonly IUserRoleCacheHandler _cacheHandler;
	private readonly IUserRoleQueryRepository _repository;

	public UserRoleCacheQueryRepository(
		IUserRoleCacheHandler cacheHandler,
		IUserRoleQueryRepository repository)
	{
		_repository = repository;
		_cacheHandler = cacheHandler;
	}

	public async Task<ICollection<UserRoleResponse>> GetAllAsync(
		UserRolesFilterQuery filter,
		UserRolesSortingQuery sorting,
		UserRolesPaginationQuery pagination,
		CurrentUserQuery current,
		CancellationToken cancellationToken)
	{
		return await _repository.GetAllAsync(filter, sorting, pagination, current, cancellationToken);
	}

	public async Task<long> GetTotalCountAsync(
		UserRolesFilterQuery filter,
		CancellationToken cancellationToken)
	{
		return await _repository.GetTotalCountAsync(filter, cancellationToken);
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

		var response = await _repository.GetByIdAsync(id, current, cancellationToken);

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
		return await _repository.ExistsByIdAsync(id, cancellationToken);
	}
}
