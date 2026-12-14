using InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Repositories;

public class AddUserRoleCommandRepositoryIntegrationTests : BaseUserRoleInfrastructureCommandIntegrationTest
{
	public AddUserRoleCommandRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddUserRoleAsync(Users, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldAddUserRole_WhenCommandIsValid()
	{
		// Act
		await Repository.AddAsync(UserRole, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(UserRole);
	}
}
