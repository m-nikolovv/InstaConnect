namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public abstract class BaseUserRoleWebCommandTest : BaseUserRoleWebTest
{
	protected BaseUserRoleWebCommandTest(IdentityWebApplicationFactory webApplicationFactory, bool isEmailConfirmed = true)
		: base(webApplicationFactory, isEmailConfirmed)
	{
	}
}
