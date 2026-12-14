using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleApplicationQueryUnitTest : BaseUserRoleQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IUserRoleQueryService Service { get; }

	protected BaseUserRoleApplicationQueryUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = UserRoleApplicationMockFactory.CreateQueryService();

		PasswordHasher.ClearCalls();
	}
}
