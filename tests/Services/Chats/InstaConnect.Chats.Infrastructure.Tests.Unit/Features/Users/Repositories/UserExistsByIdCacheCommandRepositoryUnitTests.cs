namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class UserExistsByIdCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly UserCacheCommandRepository _repository;

	public UserExistsByIdCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(ParticipantOneId, Fluent);
		Fluent.SetupMatch(ParticipantOneId);
		Fluent.SetupAnyAsync(ParticipantOneId, ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, ParticipantOne);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(ParticipantOneId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(ParticipantOneId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(ParticipantOneId, CancellationToken);
	}
}
