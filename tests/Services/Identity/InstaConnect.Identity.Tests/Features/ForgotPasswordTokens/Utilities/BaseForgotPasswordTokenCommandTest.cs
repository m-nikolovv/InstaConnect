namespace InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenCommandTest : BaseForgotPasswordTokenTest
{
	protected BaseForgotPasswordTokenCommandTest(IPasswordHasher passwordHasher) : base(passwordHasher)
	{
	}
}
