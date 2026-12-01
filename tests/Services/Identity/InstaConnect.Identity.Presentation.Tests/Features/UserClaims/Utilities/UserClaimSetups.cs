using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserClaims.Models.ValueObjects;
using InstaConnect.Identity.Presentation.Features.UserClaims.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserClaims.Utilities;

public static class UserClaimSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public UserClaimCommandController GetUserClaimCommandController()
		{
			return serviceProvider.GetRequiredService<UserClaimCommandController>();
		}

		public UserClaimQueryController GetUserClaimQueryController()
		{
			return serviceProvider.GetRequiredService<UserClaimQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public UserClaimCommandController GetUserClaimCommandController()
		{
			return serviceScope.ServiceProvider.GetUserClaimCommandController();
		}

		public UserClaimQueryController GetUserClaimQueryController()
		{
			return serviceScope.ServiceProvider.GetUserClaimQueryController();
		}

		internal async Task<UserClaim?> GetByIdAsync(
		UserClaimIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserClaimId(new(id.Id), id.Claim),
				cancellationToken);
		}

		public async Task<UserClaim?> GetByIdAsync(
		AddUserClaimApiResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<UserClaim?> GetByIdAsync(
		ActionResult<AddUserClaimApiResponse> response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<UserClaimResponse?> GetCacheByIdAsync(
			DeleteUserClaimApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserClaimId(new UserId(request.Id), request.Claim), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddUserClaimApiRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddUserClaimAsync(user, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserClaimApiRequest request,
			User user,
			UserClaim userClaim,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserClaimAsync(user, userClaim, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserClaimApiRequest request,
			UserClaim userClaim,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserClaimCacheAsync(userClaim, request.Id, cancellationToken);
		}

		public async Task AddUserClaimCacheAsync(
			DeleteUserClaimApiRequest request,
			UserClaim userClaim,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserClaimCacheAsync(userClaim, request.Id, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllUserClaimsApiRequest request,
			ICollection<User> users,
			ICollection<UserClaim> userClaims,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllUserClaimsAsync(users, userClaims, cancellationToken);
		}
	}
}
