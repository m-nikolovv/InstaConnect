namespace InstaConnect.Identity.Tests.Features.Users.Utilities;

public abstract class BaseUserCommandTest : BaseUserTest
{
	protected BaseUserCommandTest(IPasswordHasher passwordHasher) : base(passwordHasher)
	{
	}
}
