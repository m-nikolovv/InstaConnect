using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;

namespace InstaConnect.Identity.Domain.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenDomainSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IEmailConfirmationTokenCommandService GetEmailConfirmationTokenCommandService()
		{
			return serviceProvider.GetRequiredService<IEmailConfirmationTokenCommandService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IEmailConfirmationTokenCommandService GetEmailConfirmationTokenCommandService()
		{
			return serviceScope.ServiceProvider.GetEmailConfirmationTokenCommandService();
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			VerifyEmailConfirmationTokenCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id.Id, command.Id.Id, cancellationToken);
		}

		public async Task SetupAddAsync(
			AddEmailConfirmationTokenCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddEmailConfirmationTokenAsync(user, cancellationToken);
		}

		public async Task SetupVerifyAsync(
			VerifyEmailConfirmationTokenCommand command,
			User user,
			ICollection<EmailConfirmationToken> emailConfirmationTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyEmailConfirmationTokenAsync(user, emailConfirmationTokens, cancellationToken);
		}

		public async Task SetupVerifyCacheAsync(
			VerifyEmailConfirmationTokenCommand command,
			User user,
			ICollection<UserClaim> userUserClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyEmailConfirmationTokenCacheAsync(user, userUserClaims, command.Id.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			VerifyEmailConfirmationTokenCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetUserClaimCacheByIdRangeAsync(
			VerifyEmailConfirmationTokenCommand command,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserClaimCacheByIdRangeAsync(ids, command.Id.Id, cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			VerifyEmailConfirmationTokenCommand command,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, command.Id.Id, cancellationToken);
		}
	}
}
