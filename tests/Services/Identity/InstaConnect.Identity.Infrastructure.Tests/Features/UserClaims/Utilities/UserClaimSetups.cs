using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserClaims.Utilities;

public static class UserClaimSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<UserClaimResponse?> GetCacheByIdAsync(
			UserClaim userClaim,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(userClaim.Id, userClaim.Id.Id, cancellationToken);
		}

		public async Task<UserClaimResponse?> GetCacheByIdAsync(
			UserClaimId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task SetupDeleteUserClaimCacheAsync(
			UserClaim userClaim,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserClaimCacheAsync(userClaim, userClaim.Id.Id, cancellationToken);
		}
	}

}
