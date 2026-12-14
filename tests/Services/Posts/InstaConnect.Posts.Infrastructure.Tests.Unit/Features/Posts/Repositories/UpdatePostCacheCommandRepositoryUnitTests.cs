namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.Posts.Repositories;

public class UpdatePostCacheCommandRepositoryUnitTests : BasePostInfrastructureCommandUnitTest
{
	private readonly PostCacheCommandRepository _repository;

	public UpdatePostCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCollectionUpdateAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(Post, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneUpdateAsync(Post, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(Post, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(Post, CancellationToken);
	}
}
