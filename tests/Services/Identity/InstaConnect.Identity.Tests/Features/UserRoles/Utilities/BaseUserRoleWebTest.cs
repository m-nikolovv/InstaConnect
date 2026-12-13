namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public abstract class BaseUserRoleWebTest : BaseUserRoleTest, IClassFixture<IdentityWebApplicationFactory>
{
	protected IServiceScope ServiceScope { get; }

	protected BaseUserRoleWebTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory.Services.GetPasswordHasher())
	{
		ServiceScope = webApplicationFactory.Services.CreateScope();
	}
}
