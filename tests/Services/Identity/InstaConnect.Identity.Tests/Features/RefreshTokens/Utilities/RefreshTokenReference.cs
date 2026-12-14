namespace InstaConnect.Identity.Tests.Features.RefreshTokens.Utilities;

public static class RefreshTokenReference
{
	extension(ICollection<RefreshToken> refreshTokens)
	{
		public ICollection<RefreshToken> SetUser()
		{
			foreach (var refreshToken in refreshTokens)
			{
				refreshToken.SetUser();
			}

			return refreshTokens;
		}

		public RefreshToken FirstNot(RefreshToken refreshToken)
		{
			return refreshTokens.First(r => r.Id != refreshToken.Id);
		}

		public RefreshToken FirstByNotUser(User user)
		{
			return refreshTokens.First(r => r.Id.Id != user.Id);
		}
	}

	extension(RefreshToken? refreshToken)
	{
		public RefreshToken? SetUser()
		{
			refreshToken?.User?.AddRefreshToken(refreshToken);

			return refreshToken;
		}
	}
}
