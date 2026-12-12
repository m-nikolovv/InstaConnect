namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public abstract class BaseUserRoleQueryTest : BaseUserRoleTest
{
	protected BaseUserRoleQueryTest(IPasswordHasher passwordHasher, bool isEmailConfirmed = true) : base(passwordHasher, isEmailConfirmed)
	{
	}
}
