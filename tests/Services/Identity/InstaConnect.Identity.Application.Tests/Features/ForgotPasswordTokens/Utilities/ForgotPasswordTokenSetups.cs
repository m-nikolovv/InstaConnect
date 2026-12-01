using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Identity.Application.Tests.Features.ForgotPasswordTokens.Utilities;

public static class ForgotPasswordTokenSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<UserResponse?> GetCacheByIdAsync(
			VerifyForgotPasswordTokenCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddForgotPasswordTokenCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddForgotPasswordTokenAsync(user, cancellationToken);
		}

		public async Task SetupVerifyAsync(
			VerifyForgotPasswordTokenCommandRequest request,
			User user,
			ICollection<ForgotPasswordToken> forgotPasswordTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyForgotPasswordTokenAsync(user, forgotPasswordTokens, cancellationToken);
		}

		public async Task SetupVerifyCacheAsync(
			VerifyForgotPasswordTokenCommandRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyForgotPasswordTokenCacheAsync(user, userClaims, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			VerifyForgotPasswordTokenCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			VerifyForgotPasswordTokenCommandRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			VerifyForgotPasswordTokenCommandRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.Id, cancellationToken);
		}
	}

}
