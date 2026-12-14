using InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessageImages.Assertions;

namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessageImages.Repositories;

public class DeleteChatMessageImageCacheCommandRepositoryUnitTests : BaseChatMessageImageInfrastructureCommandUnitTest
{
	private readonly ChatMessageImageCacheCommandRepository _repository;

	public DeleteChatMessageImageCacheCommandRepositoryUnitTests()
	{
		_repository = new(MessageCacheHandler, new ChatMessageImageCommandRepository(Collection));
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCollectionDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(ChatMessageImage, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteAsync(ChatMessageImage, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheMessageCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(ChatMessageImage, CancellationToken);

		// Assert
		await MessageCacheHandler.ShouldHaveReceivedOneDeleteAsync(ChatMessageImage, CancellationToken);
	}
}
