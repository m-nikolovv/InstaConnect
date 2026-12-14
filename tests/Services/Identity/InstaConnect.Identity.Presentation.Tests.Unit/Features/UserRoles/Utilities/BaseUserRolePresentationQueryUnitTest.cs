using InstaConnect.Identity.Tests.Features.UserRoles.Utilities;
namespace InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationQueryUnitTest : BaseUserRoleQueryTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseUserRolePresentationQueryUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(IdentityPresentationReference.Assembly);

		PasswordHasher.ClearCalls();
	}
}
