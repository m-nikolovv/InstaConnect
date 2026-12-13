namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public abstract class BaseUserRoleQueryTest : BaseUserRoleTest
{
	protected BaseUserRoleQueryTest(IPasswordHasher passwordHasher) : base(passwordHasher)
	{
	}
}
