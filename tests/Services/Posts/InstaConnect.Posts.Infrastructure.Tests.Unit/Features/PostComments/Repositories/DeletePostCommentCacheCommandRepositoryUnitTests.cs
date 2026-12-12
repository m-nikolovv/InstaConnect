namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostComments.Repositories;

public class DeletePostCommentCacheCommandRepositoryUnitTests : BasePostCommentInfrastructureCommandUnitTest
{
	private readonly PostCommentCacheCommandRepository _repository;

	public DeletePostCommentCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommentCommandRepository(Collection, IncludeBuilderFactory), CommentCacheHandler);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCollectionDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(PostComment, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteAsync(PostComment, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(PostComment, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(PostComment, CancellationToken);
	}
}
