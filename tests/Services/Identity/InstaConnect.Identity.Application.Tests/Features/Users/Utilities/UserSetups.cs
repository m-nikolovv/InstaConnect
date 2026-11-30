using InstaConnect.Identity.Application.Features.Users.Models;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Identity.Application.Tests.Features.Users.Utilities;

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
		UpdateCurrentUserCommandResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			UpdateCurrentUserCommandRequest request,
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

		public async Task<UserResponse?> GetCacheByIdAsync(
			DeleteCurrentUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.CurrentId), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetUserByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetCurrentUserByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.CurrentId), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetUserDetailsByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetCurrentUserDetailsByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.CurrentId), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddUserAsync(user, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteCurrentUserCommandRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			ICollection<RefreshToken> refreshTokens,
			ICollection<ForgotPasswordToken> forgotPasswordTokens,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, userClaims, refreshTokens, forgotPasswordTokens, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommandRequest request,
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
			DeleteCurrentUserCommandRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userClaims, request.CurrentId, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userClaims, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteCurrentUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.CurrentId, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateCurrentUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllUsersQueryRequest request,
			ICollection<User> users,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllUsersAsync(users, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetCurrentUserByIdQueryRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetUserByIdAsync(user, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetCurrentUserDetailsByIdQueryRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetUserByIdAsync(user, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetUserByIdQueryRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetUserByIdAsync(user, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetUserDetailsByIdQueryRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetUserByIdAsync(user, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateCurrentUserCommandRequest request,
			User user,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateCurrentUserCommandRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userClaims, request.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			UpdateCurrentUserCommandRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			DeleteCurrentUserCommandRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			UpdateCurrentUserCommandRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.Id, cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			DeleteCurrentUserCommandRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.CurrentId, cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.Id, cancellationToken);
		}
	}
}
