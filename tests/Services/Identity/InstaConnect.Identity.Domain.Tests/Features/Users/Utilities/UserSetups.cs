using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;

namespace InstaConnect.Identity.Domain.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserCommandService GetCommandService()
		{
			return serviceProvider.GetRequiredService<IUserCommandService>();
		}

		public IUserQueryService GetQueryService()
		{
			return serviceProvider.GetRequiredService<IUserQueryService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserCommandService GetCommandService()
		{
			return serviceScope.ServiceProvider.GetCommandService();
		}

		public IUserQueryService GetQueryService()
		{
			return serviceScope.ServiceProvider.GetQueryService();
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

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			GetUserByIdQuery query,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(query.Id, query.Current.Id, cancellationToken);
		}

		public async Task SetupAddAsync(
			AddUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddUserAsync(user, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommand command,
			User user,
			ICollection<UserClaim> userClaims,
			ICollection<RefreshToken> refreshTokens,
			ICollection<ForgotPasswordToken> forgotPasswordTokens,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, userClaims, refreshTokens, forgotPasswordTokens, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommand command,
			User user,
			ICollection<UserClaim> userUserClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userUserClaims, command.Id, cancellationToken);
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

		public async Task SetupGetAllAsync(
			GetAllUsersQuery query,
			ICollection<User> users,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllUsersAsync(users, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetUserByIdQuery query,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetUserByIdAsync(user, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommand command,
			User user,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommand command,
			User user,
			ICollection<UserClaim> userUserClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userUserClaims, command.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetUserClaimCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserClaimCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetUserClaimCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserClaimCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, command.Id, cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, command.Id, cancellationToken);
		}
	}
}
