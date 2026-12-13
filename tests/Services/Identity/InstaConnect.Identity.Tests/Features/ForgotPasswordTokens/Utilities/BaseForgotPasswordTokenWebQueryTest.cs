namespace InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenWebQueryTest : BaseForgotPasswordTokenWebTest
{
	protected BaseForgotPasswordTokenWebQueryTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
