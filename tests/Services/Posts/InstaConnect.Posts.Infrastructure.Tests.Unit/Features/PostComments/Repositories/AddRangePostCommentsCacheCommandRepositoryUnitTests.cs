namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostComments.Repositories;

public class AddRangePostCommentsCacheCommandRepositoryUnitTests : BasePostCommentInfrastructureCommandUnitTest
{
	private readonly PostCommentCacheCommandRepository _repository;

	public AddRangePostCommentsCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommentCommandRepository(Collection, IncludeBuilderFactory), CommentCacheHandler);
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCollectionAddRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(PostComments, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddRangeAsync(PostComments, CancellationToken);
	}

	[Fact]
	public async Task AddRangeAsync_ShouldCallTheCacheHandlerDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddRangeAsync(PostComments, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteRangeAsync(PostComments, CancellationToken);
	}
}
