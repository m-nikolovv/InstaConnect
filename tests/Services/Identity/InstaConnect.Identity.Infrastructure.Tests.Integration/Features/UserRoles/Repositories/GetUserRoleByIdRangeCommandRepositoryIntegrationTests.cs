
namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Repositories;

public class GetUserRoleByIdRangeCommandRepositoryIntegrationTests : BaseUserRoleInfrastructureCommandIntegrationTest
{
	public GetUserRoleByIdRangeCommandRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetAllUserRolesAsync(Users, UserRoles, CancellationToken);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldReturnEmpty_WhenIdsAreInvalid()
	{
		// Arrange
		foreach (var userRole in UserRoles)
		{
			await ServiceScope.DeleteAsync(userRole, CancellationToken);
		}

		// Act
		var response = await Repository.GetByIdRangeAsync(UserRoleIds, CancellationToken);

		// Assert
		response.ShouldBeEmpty();
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Repository.GetByIdRangeAsync(UserRoleIds, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleIds, UserRoles);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdRangeAsync_ShouldReturnResponse_WhenCommandAndIdsAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var ids = UserRoleIdRangeBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.GetByIdRangeAsync(ids, CancellationToken);

		// Assert
		response.ShouldSatisfy(ids, UserRoles);
	}
}
