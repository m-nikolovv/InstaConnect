namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessages.Repositories;

public class AddChatMessageCacheCommandRepositoryUnitTests : BaseChatMessageInfrastructureCommandUnitTest
{
	private readonly ChatMessageCacheCommandRepository _repository;

	public AddChatMessageCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new ChatMessageCommandRepository(Collection, MessageIncludeBuilderFactory), MessageCacheHandler);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(ChatMessage, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(ChatMessage, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(ChatMessage, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(ChatMessage, CancellationToken);
	}
}
