using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleApplicationCommandUnitTest : BaseUserRoleCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IUserRoleCommandService Service { get; }

	protected BaseUserRoleApplicationCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = UserRoleApplicationMockFactory.CreateCommandService();

		PasswordHasher.ClearCalls();
	}
}
