namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class GetUserByIdCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly UserInclude _include;

	private readonly UserCacheCommandRepository _repository;

	public GetUserByIdCacheCommandRepositoryUnitTests()
	{
		_include = IncludeBuilderFactory.Create().WithChats().WithChatMessages().Build();

		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(ParticipantOneId, Fluent);
		Fluent.SetupInclude(ParticipantOneId, _include);
		Fluent.SetupMatch(ParticipantOneId);
		Fluent.SetupFirstOrDefaultAsync(ParticipantOneId, ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdAsync(ParticipantOneId, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, ParticipantOne);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(ParticipantOneId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(ParticipantOneId, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(ParticipantOneId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(ParticipantOneId, CancellationToken);
	}
}
