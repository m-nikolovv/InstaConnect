namespace InstaConnect.Identity.Tests.Features.RefreshTokens.Utilities;

public static class RefreshTokenGenerator
{
	extension(RefreshToken baseRefreshToken)
	{
		public ICollection<RefreshToken> GenerateAttached(IEnumerable<User> users)
		{
			var refreshTokens = baseRefreshToken.Generate(users);

			foreach (var refreshToken in refreshTokens.Where(r => r != baseRefreshToken))
			{
				refreshToken.User!.AddRefreshToken(refreshToken);
			}

			return refreshTokens;
		}

		public ICollection<RefreshToken> Generate(IEnumerable<User> users)
		{
			return [.. users
			   .SelectMany(user =>
				   Enumerable.Range(default, RefreshTokenDataFaker.GetRefreshTokensCount()).Select(_ =>
				   {
					  var refreshToken = new RefreshToken(
						  new(user.Id, RefreshTokenDataFaker.GetValue()),
						  RefreshTokenDataFaker.GetExpiresAtUtc(),
						  RefreshTokenDataFaker.GetCreatedAtUtc());

					  refreshToken.AddUser(user);

					  return refreshToken;
				   }))
				.Prepend(baseRefreshToken)
				.GroupBy(refreshToken => refreshToken.Id.Id)
				.SelectMany(refreshTokens => refreshTokens.Take(RefreshTokenDataFaker.GetRefreshTokensCount()))];
		}
	}
}
