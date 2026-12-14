using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleInfrastructureCommandUnitTest : BaseUserRoleCommandTest
{
	protected IUserRoleFluent Fluent { get; }

	protected IUserRoleCollection Collection { get; }

	protected IUserRoleCacheHandler CacheHandler { get; }

	protected IUserRoleIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseUserRoleInfrastructureCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Fluent = UserRoleInfrastructureMockFactory.CreateFluent();
		Collection = UserRoleInfrastructureMockFactory.CreateCollection();
		CacheHandler = UserRoleInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = UserRoleMockFactory.CreateIncludeBuilderFactory();

		PasswordHasher.ClearCalls();
	}
}
