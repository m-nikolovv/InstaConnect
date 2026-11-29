using InstaConnect.Follows.Domain.Features.Follows.Models.Responses;
using InstaConnect.Follows.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Follows.Domain.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserCommandService GetUserCommandService()
		{
			return serviceProvider.GetRequiredService<IUserCommandService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserCommandService GetUserCommandService()
		{
			return serviceScope.ServiceProvider.GetUserCommandService();
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			UpdateUserCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id, command.Id, cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			DeleteUserCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id, command.Id, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommand command,
			User user,
			User follower,
			User following,
			ICollection<Follow> followFollowers,
			ICollection<Follow> followFollowings,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, follower, following, followFollowers, followFollowings, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommand command,
			User user,
			ICollection<Follow> userFollowFollowers,
			ICollection<Follow> userFollowFollowings,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userFollowFollowers, userFollowFollowings, command.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommand command,
			User user,
			ICollection<Follow> userFollowFollowers,
			ICollection<Follow> userFollowFollowings,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userFollowFollowers, userFollowFollowings, command.Id, cancellationToken);
		}

		public async Task<ICollection<FollowResponse>> GetFollowCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<FollowId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetFollowCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<FollowResponse>> GetFollowCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<FollowId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetFollowCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddFollowCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddFollowCacheRangeAsync(follows, command.Id, cancellationToken);
		}

		public async Task AddFollowCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<Follow> follows,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddFollowCacheRangeAsync(follows, command.Id, cancellationToken);
		}
	}
}
