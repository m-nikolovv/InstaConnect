namespace InstaConnect.Identity.Tests.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenQueryTest : BaseRefreshTokenTest
{
	protected BaseRefreshTokenQueryTest(IPasswordHasher passwordHasher) : base(passwordHasher)
	{
	}
}
