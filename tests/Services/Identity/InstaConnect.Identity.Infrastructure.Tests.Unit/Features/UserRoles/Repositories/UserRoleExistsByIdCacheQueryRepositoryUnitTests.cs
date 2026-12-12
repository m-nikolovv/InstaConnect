namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class UserRoleExistsByIdCacheQueryRepositoryUnitTests : BaseUserRoleInfrastructureQueryUnitTest
{
	private readonly UserRoleCacheQueryRepository _repository;

	public UserRoleExistsByIdCacheQueryRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserRoleQueryRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(UserRoleId, Fluent);
		Fluent.SetupMatch(UserRoleId);
		Fluent.SetupAnyAsync(UserRoleId, UserRole, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, UserRole);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(UserRoleId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(UserRoleId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(UserRoleId, CancellationToken);
	}
}
