using InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Repositories;

public class DeleteUserRoleCommandRepositoryIntegrationTests : BaseUserRoleInfrastructureCommandIntegrationTest
{
	public DeleteUserRoleCommandRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeleteUserRoleAsync(Users, UserRole, CancellationToken);
		await ServiceScope.SetupDeleteUserRoleCacheAsync(UserRole, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserRole_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(UserRole, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUserRole_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(UserRole, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRole, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}
}
