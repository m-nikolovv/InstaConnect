using InstaConnect.Identity.Domain.Features.UserRoles.Helpers;
using InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

namespace InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Factories;

public class CreateUserRoleFactoryUnitTests : BaseUserRoleDomainCommandUnitTest
{
	private readonly UserRoleFactory _factory;

	public CreateUserRoleFactoryUnitTests()
	{
		_factory = new(DateTimeProvider);

		DateTimeProvider.SetupGetOffsetUtcNow(UserRole);
	}

	[Fact]
	public void Create_ShouldCreateUserRole_WhenRequestIsValid()
	{
		// Act
		var response = _factory.Create(UserRoleId.Id, UserRoleId.Role);

		// Assert
		response.ShouldSatisfy(UserRole);
	}

	[Fact]
	public void Create_ShouldCallTheDateTimeProviderGetOffsetUtcNow_WhenRequestIsValid()
	{
		// Act
		_factory.Create(UserRoleId.Id, UserRoleId.Role);

		// Assert
		DateTimeProvider.ShouldHaveReceivedOneGetOffsetUtcNow();
	}
}
