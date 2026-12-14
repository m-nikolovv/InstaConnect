using InstaConnect.Posts.Infrastructure.Tests.Features.PostCommentImages.Assertions;

namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostCommentImages.Repositories;

public class DeleteRangePostCommentImagesCacheCommandRepositoryUnitTests : BasePostCommentImageInfrastructureCommandUnitTest
{
	private readonly PostCommentImageCacheCommandRepository _repository;

	public DeleteRangePostCommentImagesCacheCommandRepositoryUnitTests()
	{
		_repository = new(CommentCacheHandler, new PostCommentImageCommandRepository(Collection));
	}

	[Fact]
	public async Task DeleteRangeAsync_ShouldCallTheCollectionDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteRangeAsync(PostCommentImages, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteRangeAsync(PostCommentImages, CancellationToken);
	}

	[Fact]
	public async Task DeleteRangeAsync_ShouldCallTheCommentCacheHandlerDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteRangeAsync(PostCommentImages, CancellationToken);

		// Assert
		await CommentCacheHandler.ShouldHaveReceivedOneDeleteRangeAsync(PostCommentImages, CancellationToken);
	}
}
