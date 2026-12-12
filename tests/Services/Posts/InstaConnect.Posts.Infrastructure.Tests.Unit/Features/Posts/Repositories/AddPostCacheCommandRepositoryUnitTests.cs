namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.Posts.Repositories;

public class AddPostCacheCommandRepositoryUnitTests : BasePostInfrastructureCommandUnitTest
{
	private readonly PostCacheCommandRepository _repository;

	public AddPostCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(Post, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(Post, CancellationToken);
	}
}
