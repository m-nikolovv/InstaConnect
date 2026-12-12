namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Follows.Repositories;

public class DeleteFollowCacheCommandRepositoryUnitTests : BaseFollowInfrastructureCommandUnitTest
{
	private readonly FollowCacheCommandRepository _repository;

	public DeleteFollowCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new FollowCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCollectionDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(Follow, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteAsync(Follow, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(Follow, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(Follow, CancellationToken);
	}
}
