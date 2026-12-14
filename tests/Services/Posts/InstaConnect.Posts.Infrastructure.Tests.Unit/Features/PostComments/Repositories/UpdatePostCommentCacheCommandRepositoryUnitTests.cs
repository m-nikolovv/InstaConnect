namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostComments.Repositories;

public class UpdatePostCommentCacheCommandRepositoryUnitTests : BasePostCommentInfrastructureCommandUnitTest
{
	private readonly PostCommentCacheCommandRepository _repository;

	public UpdatePostCommentCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommentCommandRepository(Collection, IncludeBuilderFactory), CommentCacheHandler);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCollectionUpdateAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(PostComment, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneUpdateAsync(PostComment, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCommentCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(PostComment, CancellationToken);

		// Assert
		await CommentCacheHandler.ShouldHaveReceivedOneDeleteAsync(PostComment, CancellationToken);
	}
}
