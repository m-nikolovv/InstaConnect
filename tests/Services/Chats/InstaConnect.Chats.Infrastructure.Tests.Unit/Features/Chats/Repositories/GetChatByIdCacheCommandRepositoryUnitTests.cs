namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Chats.Repositories;

public class GetChatByIdCacheCommandRepositoryUnitTests : BaseChatInfrastructureCommandUnitTest
{
	private readonly ChatInclude _include;

	private readonly ChatCacheCommandRepository _repository;

	public GetChatByIdCacheCommandRepositoryUnitTests()
	{
		_include = IncludeBuilderFactory.Create().WithParticipantOne().WithParticipantTwo().Build();

		_repository = new(CacheHandler, new ChatCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(ChatId, Fluent);
		Fluent.SetupInclude(ChatId, _include);
		Fluent.SetupMatch(ChatId);
		Fluent.SetupFirstOrDefaultAsync(ChatId, Chat, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdAsync(ChatId, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(ChatId, Chat);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ChatId, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(ChatId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ChatId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(ChatId, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ChatId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(ChatId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(ChatId, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(ChatId, CancellationToken);
	}
}
