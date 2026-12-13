using InstaConnect.Follows.Domain.Features.Follows.Models.Responses;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Follows.Infrastructure.Tests.Features.Follows.Utilities;

public static class FollowSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<FollowResponse?> GetCacheByIdAsync(
			Follow follow,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(follow.Id, follow.Id.FollowerId, cancellationToken);
		}

		public async Task<FollowResponse?> GetCacheByIdAsync(
			FollowId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task SetupDeleteFollowCacheAsync(
			Follow follow,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteFollowCacheAsync(follow, follow.Id.FollowerId, cancellationToken);
		}
	}

}
