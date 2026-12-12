using InstaConnect.Identity.Tests.Features.UserRoles.Utilities;
namespace InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationCommandUnitTest : BaseUserRoleCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseUserRolePresentationCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(IdentityPresentationReference.Assembly);

		PasswordHasher.ClearCalls();
	}
}
