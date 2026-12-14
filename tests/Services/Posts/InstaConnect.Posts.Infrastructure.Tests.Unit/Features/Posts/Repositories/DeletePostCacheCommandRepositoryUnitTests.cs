namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.Posts.Repositories;

public class DeletePostCacheCommandRepositoryUnitTests : BasePostInfrastructureCommandUnitTest
{
	private readonly PostCacheCommandRepository _repository;

	public DeletePostCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCollectionDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(Post, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteAsync(Post, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(Post, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(Post, CancellationToken);
	}
}
