namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class UserRoleExistsByIdCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleCommandRepository _repository;

	public UserRoleExistsByIdCommandRepositoryUnitTests()
	{
		_repository = new(Collection, CacheHandler, IncludeBuilderFactory);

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
