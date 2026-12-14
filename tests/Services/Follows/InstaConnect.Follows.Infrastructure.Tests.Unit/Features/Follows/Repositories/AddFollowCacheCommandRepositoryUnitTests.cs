namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Follows.Repositories;

public class AddFollowCacheCommandRepositoryUnitTests : BaseFollowInfrastructureCommandUnitTest
{
	private readonly FollowCacheCommandRepository _repository;

	public AddFollowCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new FollowCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(Follow, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(Follow, CancellationToken);
	}
}
