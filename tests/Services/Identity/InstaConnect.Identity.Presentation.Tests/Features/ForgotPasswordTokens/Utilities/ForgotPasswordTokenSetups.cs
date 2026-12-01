using InstaConnect.Identity.Domain.Features.ForgotPasswordTokens.Models.Entities;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.Users.Models.Responses;
using InstaConnect.Identity.Presentation.Features.ForgotPasswordTokens.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Utilities;

public static class ForgotPasswordTokenSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public ForgotPasswordTokenCommandController GetForgotPasswordTokenCommandController()
		{
			return serviceProvider.GetRequiredService<ForgotPasswordTokenCommandController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public ForgotPasswordTokenCommandController GetForgotPasswordTokenCommandController()
		{
			return serviceScope.ServiceProvider.GetForgotPasswordTokenCommandController();
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			VerifyForgotPasswordTokenApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddForgotPasswordTokenApiRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddForgotPasswordTokenAsync(user, cancellationToken);
		}

		public async Task SetupVerifyAsync(
			VerifyForgotPasswordTokenApiRequest request,
			User user,
			ICollection<ForgotPasswordToken> forgotPasswordTokens,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyForgotPasswordTokenAsync(user, forgotPasswordTokens, cancellationToken);
		}

		public async Task SetupVerifyCacheAsync(
			VerifyForgotPasswordTokenApiRequest request,
			User user,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupVerifyForgotPasswordTokenCacheAsync(user, userClaims, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			VerifyForgotPasswordTokenApiRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task<ICollection<UserClaimResponse>> GetCacheByIdRangeAsync(
			VerifyForgotPasswordTokenApiRequest request,
			IEnumerable<UserClaimId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddUserClaimCacheRangeAsync(
			VerifyForgotPasswordTokenApiRequest request,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheRangeAsync(userClaims, request.Id, cancellationToken);
		}
	}
}
