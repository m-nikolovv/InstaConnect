namespace InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenWebCommandTest : BaseEmailConfirmationTokenWebTest
{
	protected BaseEmailConfirmationTokenWebCommandTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
