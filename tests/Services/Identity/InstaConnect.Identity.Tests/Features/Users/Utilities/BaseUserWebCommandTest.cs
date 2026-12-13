namespace InstaConnect.Identity.Tests.Features.Users.Utilities;

public abstract class BaseUserWebCommandTest : BaseUserWebTest
{
	protected BaseUserWebCommandTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
