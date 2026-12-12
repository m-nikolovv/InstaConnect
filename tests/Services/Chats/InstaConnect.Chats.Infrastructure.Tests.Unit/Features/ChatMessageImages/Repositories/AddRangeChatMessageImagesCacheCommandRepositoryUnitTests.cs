using InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessageImages.Assertions;

namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessageImages.Repositories;

public class AddRangeChatMessageImagesCacheCommandRepositoryUnitTests : BaseChatMessageImageInfrastructureCommandUnitTest
{
	private readonly ChatMessageImageCacheCommandRepository _repository;

	public AddRangeChatMessageImagesCacheCommandRepositoryUnitTests()
	{
		_repository = new(MessageCacheHandler, new ChatMessageImageCommandRepository(Collection));
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCollectionAddRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(ChatMessageImages, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddRangeAsync(ChatMessageImages, CancellationToken);
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheMessageCacheHandlerDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(ChatMessageImages, CancellationToken);

		// Assert
		await MessageCacheHandler.ShouldHaveReceivedOneDeleteRangeAsync(ChatMessageImages, CancellationToken);
	}
}
