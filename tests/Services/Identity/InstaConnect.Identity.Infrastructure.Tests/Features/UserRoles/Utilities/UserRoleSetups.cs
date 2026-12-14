using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

public static class UserRoleSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<UserRoleResponse?> GetCacheByIdAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(userRole.Id, userRole.Id.Id, cancellationToken);
		}

		public async Task<UserRoleResponse?> GetCacheByIdAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task SetupDeleteUserRoleCacheAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserRoleCacheAsync(userRole, userRole.Id.Id, cancellationToken);
		}
	}

}
