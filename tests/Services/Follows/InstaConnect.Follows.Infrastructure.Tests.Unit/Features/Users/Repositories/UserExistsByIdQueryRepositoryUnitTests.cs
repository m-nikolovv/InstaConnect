namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class UserExistsByIdQueryRepositoryUnitTests : BaseUserInfrastructureQueryUnitTest
{
	private readonly UserQueryRepository _repository;

	public UserExistsByIdQueryRepositoryUnitTests()
	{
		_repository = new(Collection);

		Collection.SetupAggregateFluent(FollowerId, Fluent);
		Fluent.SetupMatch(FollowerId);
		Fluent.SetupAnyAsync(FollowerId, Follower, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowerId, Follower);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(FollowerId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(FollowerId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(FollowerId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(FollowerId, CancellationToken);
	}
}
