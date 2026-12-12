using InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessageImages.Assertions;

namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessageImages.Repositories;

public class DeleteRangeChatMessageImagesCacheCommandRepositoryUnitTests : BaseChatMessageImageInfrastructureCommandUnitTest
{
	private readonly ChatMessageImageCacheCommandRepository _repository;

	public DeleteRangeChatMessageImagesCacheCommandRepositoryUnitTests()
	{
		_repository = new(MessageCacheHandler, new ChatMessageImageCommandRepository(Collection));
	}

	[Fact]
	public async Task DeleteRangeAsync_ShouldCallTheCollectionDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteRangeAsync(ChatMessageImages, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteRangeAsync(ChatMessageImages, CancellationToken);
	}

	[Fact]
	public async Task DeleteRangeAsync_ShouldCallTheMessageCacheHandlerDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteRangeAsync(ChatMessageImages, CancellationToken);

		// Assert
		await MessageCacheHandler.ShouldHaveReceivedOneDeleteRangeAsync(ChatMessageImages, CancellationToken);
	}
}
