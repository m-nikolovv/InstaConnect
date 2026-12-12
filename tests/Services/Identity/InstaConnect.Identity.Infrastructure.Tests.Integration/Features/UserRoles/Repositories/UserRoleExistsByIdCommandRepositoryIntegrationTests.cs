using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Repositories;

public class UserRoleExistsByIdCommandRepositoryIntegrationTests : BaseUserRoleInfrastructureCommandIntegrationTest
{
	public UserRoleExistsByIdCommandRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetUserRoleByIdAsync(User, UserRole, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(UserRole, CancellationToken);

		// Act
		var response = await Repository.ExistsByIdAsync(UserRoleId, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, userRole);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Repository.ExistsByIdAsync(UserRoleId, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = UserRoleIdBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.ExistsByIdAsync(id, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, userRole);
	}
}
