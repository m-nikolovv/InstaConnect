using InstaConnect.Follows.Application.Features.Users.Models;
using InstaConnect.Follows.Domain.Features.Follows.Models.Responses;
using InstaConnect.Follows.Domain.Features.Follows.Models.ValueObjects;
using InstaConnect.Follows.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Follows.Application.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<User?> GetByIdAsync(
		UserIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserId(id.Id),
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
			AddUserCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
			UpdateUserCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			UpdateUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			DeleteUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommandRequest request,
			User user,
			User follower,
			User following,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, follower, following, follows, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, follows, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommandRequest request,
			User user,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, follows, request.Id, cancellationToken);
		}

		public async Task<ICollection<FollowResponse>> GetCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<FollowId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task<ICollection<FollowResponse>> GetCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<FollowId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddFollowCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddFollowCacheRangeAsync(follows, request.Id, cancellationToken);
		}

		public async Task AddFollowCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddFollowCacheRangeAsync(follows, request.Id, cancellationToken);
		}
	}
}
