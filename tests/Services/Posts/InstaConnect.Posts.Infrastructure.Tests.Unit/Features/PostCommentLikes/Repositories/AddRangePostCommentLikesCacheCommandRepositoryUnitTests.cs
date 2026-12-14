namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostCommentLikes.Repositories;

public class AddRangePostCommentLikesCacheCommandRepositoryUnitTests : BasePostCommentLikeInfrastructureCommandUnitTest
{
	private readonly PostCommentLikeCacheCommandRepository _repository;

	public AddRangePostCommentLikesCacheCommandRepositoryUnitTests()
	{
		_repository = new(CommentCacheHandler, new PostCommentLikeCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCollectionAddRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(PostCommentLikes, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddRangeAsync(PostCommentLikes, CancellationToken);
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCommentCacheHandlerDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(PostCommentLikes, CancellationToken);

		// Assert
		await CommentCacheHandler.ShouldHaveReceivedOneDeleteRangeAsync(PostCommentLikes, CancellationToken);
	}
}
