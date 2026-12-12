namespace InstaConnect.Identity.Application.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleApplicationQueryIntegrationTest : BaseUserRoleWebQueryTest
{
	protected IApplicationSender Sender { get; }

	protected BaseUserRoleApplicationQueryIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Sender = ServiceScope.GetSender();
	}
}
