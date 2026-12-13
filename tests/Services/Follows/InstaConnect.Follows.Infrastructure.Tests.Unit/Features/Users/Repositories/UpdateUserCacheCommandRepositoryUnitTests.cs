namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class UpdateUserCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly UserCacheCommandRepository _repository;

	public UpdateUserCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCollectionUpdateAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(Follower, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneUpdateAsync(Follower, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(Follower, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(Follower, CancellationToken);
	}
}
