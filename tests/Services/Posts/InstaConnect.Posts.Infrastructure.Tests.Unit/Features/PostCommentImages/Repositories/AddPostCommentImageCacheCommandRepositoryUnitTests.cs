using InstaConnect.Posts.Infrastructure.Tests.Features.PostCommentImages.Assertions;

namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostCommentImages.Repositories;

public class AddPostCommentImageCacheCommandRepositoryUnitTests : BasePostCommentImageInfrastructureCommandUnitTest
{
	private readonly PostCommentImageCacheCommandRepository _repository;

	public AddPostCommentImageCacheCommandRepositoryUnitTests()
	{
		_repository = new(CommentCacheHandler, new PostCommentImageCommandRepository(Collection));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(PostCommentImage, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(PostCommentImage, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCommentCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(PostCommentImage, CancellationToken);

		// Assert
		await CommentCacheHandler.ShouldHaveReceivedOneDeleteAsync(PostCommentImage, CancellationToken);
	}
}
