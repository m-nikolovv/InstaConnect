using InstaConnect.Posts.Infrastructure.Tests.Features.PostImages.Assertions;

namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostImages.Repositories;

public class AddPostImageCacheCommandRepositoryUnitTests : BasePostImageInfrastructureCommandUnitTest
{
	private readonly PostImageCacheCommandRepository _repository;

	public AddPostImageCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostImageCommandRepository(Collection));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(PostImage, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(PostImage, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(PostImage, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(PostImage, CancellationToken);
	}
}
