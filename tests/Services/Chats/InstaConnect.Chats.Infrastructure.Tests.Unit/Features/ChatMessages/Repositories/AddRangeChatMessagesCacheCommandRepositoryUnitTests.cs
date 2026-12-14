namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessages.Repositories;

public class AddRangeChatMessagesCacheCommandRepositoryUnitTests : BaseChatMessageInfrastructureCommandUnitTest
{
	private readonly ChatMessageCacheCommandRepository _repository;

	public AddRangeChatMessagesCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new ChatMessageCommandRepository(Collection, MessageIncludeBuilderFactory), MessageCacheHandler);
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCollectionAddRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(ChatMessages, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddRangeAsync(ChatMessages, CancellationToken);
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCacheHandlerDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(ChatMessages, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteRangeAsync(ChatMessages, CancellationToken);
	}
}
