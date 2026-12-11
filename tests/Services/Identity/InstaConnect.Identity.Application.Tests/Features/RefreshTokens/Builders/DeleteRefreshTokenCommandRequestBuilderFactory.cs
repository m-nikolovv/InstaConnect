namespace InstaConnect.Identity.Application.Tests.Features.RefreshTokens.Builders;

public class DeleteRefreshTokenCommandRequestBuilderFactory
{
	public DeleteRefreshTokenCommandRequestBuilder Create(RefreshToken refreshToken)
	{
		return new(refreshToken);
	}
}
