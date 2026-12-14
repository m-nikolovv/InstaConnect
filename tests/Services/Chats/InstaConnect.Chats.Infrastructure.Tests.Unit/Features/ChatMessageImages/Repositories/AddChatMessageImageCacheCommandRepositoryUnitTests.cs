using InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessageImages.Assertions;

namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.ChatMessageImages.Repositories;

public class AddChatMessageImageCacheCommandRepositoryUnitTests : BaseChatMessageImageInfrastructureCommandUnitTest
{
	private readonly ChatMessageImageCacheCommandRepository _repository;

	public AddChatMessageImageCacheCommandRepositoryUnitTests()
	{
		_repository = new(MessageCacheHandler, new ChatMessageImageCommandRepository(Collection));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(ChatMessageImage, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(ChatMessageImage, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheMessageCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(ChatMessageImage, CancellationToken);

		// Assert
		await MessageCacheHandler.ShouldHaveReceivedOneDeleteAsync(ChatMessageImage, CancellationToken);
	}
}
