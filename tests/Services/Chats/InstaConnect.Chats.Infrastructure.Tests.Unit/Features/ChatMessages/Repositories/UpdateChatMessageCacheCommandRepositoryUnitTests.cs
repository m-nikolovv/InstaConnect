namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessages.Repositories;

public class UpdateChatMessageCacheCommandRepositoryUnitTests : BaseChatMessageInfrastructureCommandUnitTest
{
	private readonly ChatMessageCacheCommandRepository _repository;

	public UpdateChatMessageCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new ChatMessageCommandRepository(Collection, MessageIncludeBuilderFactory), MessageCacheHandler);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCollectionUpdateAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(ChatMessage, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneUpdateAsync(ChatMessage, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheMessageCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(ChatMessage, CancellationToken);

		// Assert
		await MessageCacheHandler.ShouldHaveReceivedOneDeleteAsync(ChatMessage, CancellationToken);
	}
}
