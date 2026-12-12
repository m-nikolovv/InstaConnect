using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleInfrastructureQueryIntegrationTest : BaseUserRoleWebQueryTest
{
	protected IUserRoleQueryRepository Repository { get; }

	protected BaseUserRoleInfrastructureQueryIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetRoleQueryRepository();
	}
}
