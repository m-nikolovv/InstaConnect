using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.Users.Models.Responses;
using InstaConnect.Identity.Presentation.Features.EmailConfirmationTokens.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public EmailConfirmationTokenCommandController GetEmailConfirmationTokenCommandController()
		{
			return serviceProvider.GetRequiredService<EmailConfirmationTokenCommandController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public EmailConfirmationTokenCommandController GetEmailConfirmationTokenCommandController()
		{
			return serviceScope.ServiceProvider.GetEmailConfirmationTokenCommandController();
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			VerifyEmailConfirmationTokenApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddEmailConfirmationTokenApiRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddEmailConfirmationTokenAsync(user, cancellationToken);
		}

		public async Task SetupVerifyAsync(
			VerifyEmailConfirmationTokenApiRequest request,
			User user,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyEmailConfirmationTokenAsync(user, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupVerifyCacheAsync(
			VerifyEmailConfirmationTokenApiRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyEmailConfirmationTokenCacheAsync(user, userClaims, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			VerifyEmailConfirmationTokenApiRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			VerifyEmailConfirmationTokenApiRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			VerifyEmailConfirmationTokenApiRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.Id, cancellationToken);
		}
	}
}
