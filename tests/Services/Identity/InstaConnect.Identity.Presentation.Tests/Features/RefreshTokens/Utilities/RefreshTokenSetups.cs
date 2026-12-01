using InstaConnect.Identity.Domain.Features.RefreshTokens.Models.ValueObjects;
using InstaConnect.Identity.Presentation.Features.RefreshTokens.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.RefreshTokens.Utilities;

public static class RefreshTokenSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public RefreshTokenCommandController GetRefreshTokenCommandController()
		{
			return serviceProvider.GetRequiredService<RefreshTokenCommandController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public RefreshTokenCommandController GetRefreshTokenCommandController()
		{
			return serviceScope.ServiceProvider.GetRefreshTokenCommandController();
		}

		public async Task<RefreshToken?> GetByIdAsync(
			RefreshTokenCookieApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new RefreshTokenId(new(response.IdCookie.GetStringValue()), response.ValueCookie.GetStringValue()),
				cancellationToken);
		}

		public async Task SetupAddAsync(
			IssueRefreshTokenApiRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddRefreshTokenAsync(user, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteCurrentRefreshTokenApiRequest request,
			User user,
			RefreshToken refreshToken,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteRefreshTokenAsync(user, refreshToken, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			RotateRefreshTokenApiRequest request,
			User user,
			RefreshToken refreshToken,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateRefreshTokenAsync(user, refreshToken, cancellationToken);
		}
	}
}
