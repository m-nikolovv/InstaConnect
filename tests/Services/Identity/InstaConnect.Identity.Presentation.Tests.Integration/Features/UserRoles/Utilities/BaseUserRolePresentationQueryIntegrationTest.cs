using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationQueryIntegrationTest : BaseUserRoleWebQueryTest
{
	protected UserRoleQueryController Controller { get; }

	protected BaseUserRolePresentationQueryIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetUserRoleQueryController();
	}
}
