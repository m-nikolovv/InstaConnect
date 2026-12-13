namespace InstaConnect.Identity.Tests.Features.Users.Utilities;

public abstract class BaseUserWebQueryTest : BaseUserWebTest
{
	protected BaseUserWebQueryTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
