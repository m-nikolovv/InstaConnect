using InstaConnect.Common.Infrastructure.Features.Caches.Abstractions;
using InstaConnect.Identity.Infrastructure.Features.UserRoles.Models.Options;
using InstaConnect.Identity.Infrastructure.Features.UserRoles.Utilities;
using InstaConnect.Identity.Infrastructure.Features.Users.Utilities;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Caches;

internal class UserRoleCacheHandler : IUserRoleCacheHandler
{
	private readonly ICacheHandler _cacheHandler;
	private readonly UserRoleCacheOptions _cacheOptions;

	public UserRoleCacheHandler(ICacheHandler cacheHandler, UserRoleCacheOptions cacheOptions)
	{
		_cacheHandler = cacheHandler;
		_cacheOptions = cacheOptions;
	}

	public async Task<UserRoleResponse?> GetByIdAsync(UserRoleId id, UserId currentUserId, CancellationToken cancellationToken)
	{
		return await _cacheHandler.GetAsync<UserRoleResponse>(UserRoleCacheUtilities.GetResponseByIdKey(id, currentUserId), cancellationToken);
	}

	public async Task<ICollection<UserRoleResponse>> GetByIdRangeAsync(IEnumerable<UserRoleId> ids, UserId currentUserId, CancellationToken cancellationToken)
	{
		return await _cacheHandler.GetRangeAsync<UserRoleResponse>(UserRoleCacheUtilities.GetResponseByIdKeyRange(ids, currentUserId), cancellationToken);
	}

	public async Task AddAsync(UserRoleResponse response, UserId currentUserId, CancellationToken cancellationToken)
	{
		await _cacheHandler.SetAsync(
			UserRoleCacheUtilities.GetResponseByIdKey(response.Id, currentUserId),
			response,
			_cacheOptions.Expirations[UserRoleCacheUtilities.GetResponseByIdKeyPrefix],
			[UserRoleCacheUtilities.GetTag(response.Id)],
			[UserCacheUtilities.GetTag(response.Id.Id)],
			cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<UserRoleResponse> responses, UserId currentUserId, CancellationToken cancellationToken)
	{
		foreach (var response in responses)
		{
			await AddAsync(response, currentUserId, cancellationToken);
		}
	}

	public async Task DeleteAsync(UserRoleId id, CancellationToken cancellationToken)
	{
		await _cacheHandler.RemoveByTagAsync(UserRoleCacheUtilities.GetTag(id), cancellationToken);
	}

	public async Task DeleteRangeAsync(IEnumerable<UserRoleId> ids, CancellationToken cancellationToken)
	{
		await _cacheHandler.RemoveByTagRangeAsync(UserRoleCacheUtilities.GetTagRange(ids), cancellationToken);
	}
}
