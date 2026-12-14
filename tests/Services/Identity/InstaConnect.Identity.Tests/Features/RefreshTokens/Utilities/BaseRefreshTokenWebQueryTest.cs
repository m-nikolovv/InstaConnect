namespace InstaConnect.Identity.Tests.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenWebQueryTest : BaseRefreshTokenWebTest
{
	protected BaseRefreshTokenWebQueryTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
