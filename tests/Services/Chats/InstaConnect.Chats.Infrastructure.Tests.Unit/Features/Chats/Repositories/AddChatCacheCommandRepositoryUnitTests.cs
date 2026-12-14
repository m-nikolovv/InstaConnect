namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Chats.Repositories;

public class AddChatCacheCommandRepositoryUnitTests : BaseChatInfrastructureCommandUnitTest
{
	private readonly ChatCacheCommandRepository _repository;

	public AddChatCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new ChatCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(Chat, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(Chat, CancellationToken);
	}
}
