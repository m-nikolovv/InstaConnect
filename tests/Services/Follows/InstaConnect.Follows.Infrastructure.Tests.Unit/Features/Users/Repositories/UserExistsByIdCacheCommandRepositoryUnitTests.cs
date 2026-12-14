namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class UserExistsByIdCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly UserCacheCommandRepository _repository;

	public UserExistsByIdCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(FollowerId, Fluent);
		Fluent.SetupMatch(FollowerId);
		Fluent.SetupAnyAsync(FollowerId, Follower, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowerId, Follower);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(FollowerId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(FollowerId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(FollowerId, CancellationToken);
	}
}
