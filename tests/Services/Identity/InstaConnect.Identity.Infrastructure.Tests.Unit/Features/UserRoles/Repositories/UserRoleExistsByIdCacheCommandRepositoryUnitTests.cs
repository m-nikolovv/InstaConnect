namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class UserRoleExistsByIdCacheCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleCacheCommandRepository _repository;

	public UserRoleExistsByIdCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserRoleCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(UserRoleId, Fluent);
		Fluent.SetupMatch(UserRoleId);
		Fluent.SetupAnyAsync(UserRoleId, UserRole, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, UserRole);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(UserRoleId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(UserRoleId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(UserRoleId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(UserRoleId, CancellationToken);
	}
}
