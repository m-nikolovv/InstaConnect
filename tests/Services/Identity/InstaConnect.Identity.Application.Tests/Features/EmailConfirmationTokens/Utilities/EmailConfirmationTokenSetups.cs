using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Identity.Application.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<UserResponse?> GetCacheByIdAsync(
			VerifyEmailConfirmationTokenCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddEmailConfirmationTokenCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddEmailConfirmationTokenAsync(user, cancellationToken);
		}

		public async Task SetupVerifyAsync(
			VerifyEmailConfirmationTokenCommandRequest request,
			User user,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyEmailConfirmationTokenAsync(user, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupVerifyCacheAsync(
			VerifyEmailConfirmationTokenCommandRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyEmailConfirmationTokenCacheAsync(user, userClaims, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			VerifyEmailConfirmationTokenCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			VerifyEmailConfirmationTokenCommandRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			VerifyEmailConfirmationTokenCommandRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.Id, cancellationToken);
		}
	}

}
