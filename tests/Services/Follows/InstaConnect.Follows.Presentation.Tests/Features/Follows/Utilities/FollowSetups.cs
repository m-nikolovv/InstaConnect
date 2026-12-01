using InstaConnect.Follows.Domain.Features.Follows.Models.Responses;
using InstaConnect.Follows.Domain.Features.Follows.Models.ValueObjects;
using InstaConnect.Follows.Presentation.Features.Follows.Controllers.v1;

namespace InstaConnect.Follows.Presentation.Tests.Features.Follows.Utilities;

public static class FollowSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public FollowCommandController GetFollowCommandController()
		{
			return serviceProvider.GetRequiredService<FollowCommandController>();
		}

		public FollowQueryController GetFollowQueryController()
		{
			return serviceProvider.GetRequiredService<FollowQueryController>();
		}

		public FollowingFollowQueryController GetFollowingFollowQueryController()
		{
			return serviceProvider.GetRequiredService<FollowingFollowQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public FollowCommandController GetFollowCommandController()
		{
			return serviceScope.ServiceProvider.GetFollowCommandController();
		}

		public FollowQueryController GetFollowQueryController()
		{
			return serviceScope.ServiceProvider.GetFollowQueryController();
		}

		public FollowingFollowQueryController GetFollowingFollowQueryController()
		{
			return serviceScope.ServiceProvider.GetFollowingFollowQueryController();
		}

		internal async Task<Follow?> GetByIdAsync(
		FollowIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new FollowId(
							   new(id.FollowerId),
							   new(id.FollowingId)),
				cancellationToken);
		}

		public async Task<Follow?> GetByIdAsync(
		AddFollowApiResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<Follow?> GetByIdAsync(
		ActionResult<AddFollowApiResponse> response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<FollowResponse?> GetCacheByIdAsync(
			DeleteFollowApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new FollowId(new UserId(request.FollowerId), new UserId(request.FollowingId)), new UserId(request.FollowerId), cancellationToken);
		}

		public async Task<FollowResponse?> GetCacheByIdAsync(
			GetFollowByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new FollowId(new UserId(request.FollowerId), new UserId(request.FollowingId)), new UserId(request.CurrentUserId), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddFollowApiRequest request,
			User follower,
			User following,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddFollowAsync(follower, following, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteFollowApiRequest request,
			User follower,
			User following,
			Follow follow,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteFollowAsync(follower, following, follow, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteFollowApiRequest request,
			Follow follow,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteFollowCacheAsync(follow, request.FollowerId, cancellationToken);
		}

		public async Task AddFollowCacheAsync(
			DeleteFollowApiRequest request,
			Follow follow,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddFollowCacheAsync(follow, request.FollowerId, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllFollowsApiRequest request,
			ICollection<User> followers,
			ICollection<User> followings,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllFollowsAsync(followers, followings, follows, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllFollowsForFollowingApiRequest request,
			ICollection<User> followers,
			ICollection<User> followings,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllFollowsAsync(followers, followings, follows, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetFollowByIdApiRequest request,
			User follower,
			User following,
			Follow follow,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetFollowByIdAsync(follower, following, follow, cancellationToken);
		}
	}
}
