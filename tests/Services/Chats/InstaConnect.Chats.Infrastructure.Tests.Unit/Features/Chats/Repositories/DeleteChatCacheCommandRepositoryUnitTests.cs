namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Chats.Repositories;

public class DeleteChatCacheCommandRepositoryUnitTests : BaseChatInfrastructureCommandUnitTest
{
	private readonly ChatCacheCommandRepository _repository;

	public DeleteChatCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new ChatCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCollectionDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(Chat, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteAsync(Chat, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(Chat, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(Chat, CancellationToken);
	}
}
