namespace InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenWebCommandTest : BaseForgotPasswordTokenWebTest
{
	protected BaseForgotPasswordTokenWebCommandTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
