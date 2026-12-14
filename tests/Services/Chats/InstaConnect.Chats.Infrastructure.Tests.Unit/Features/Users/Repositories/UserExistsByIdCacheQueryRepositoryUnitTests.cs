namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class UserExistsByIdCacheQueryRepositoryUnitTests : BaseUserInfrastructureQueryUnitTest
{
	private readonly UserCacheQueryRepository _repository;

	public UserExistsByIdCacheQueryRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserQueryRepository(Collection));

		Collection.SetupAggregateFluent(ParticipantOneId, Fluent);
		Fluent.SetupMatch(ParticipantOneId);
		Fluent.SetupAnyAsync(ParticipantOneId, ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, ParticipantOne);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(ParticipantOneId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(ParticipantOneId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(ParticipantOneId, CancellationToken);
	}
}
