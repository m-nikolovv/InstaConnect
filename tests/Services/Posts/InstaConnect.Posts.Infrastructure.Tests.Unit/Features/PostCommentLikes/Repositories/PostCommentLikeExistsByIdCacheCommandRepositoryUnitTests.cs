namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostCommentLikes.Repositories;

public class PostCommentLikeExistsByIdCacheCommandRepositoryUnitTests : BasePostCommentLikeInfrastructureCommandUnitTest
{
	private readonly PostCommentLikeCacheCommandRepository _repository;

	public PostCommentLikeExistsByIdCacheCommandRepositoryUnitTests()
	{
		_repository = new(CommentCacheHandler, new PostCommentLikeCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(PostCommentLikeId, Fluent);
		Fluent.SetupMatch(PostCommentLikeId);
		Fluent.SetupAnyAsync(PostCommentLikeId, PostCommentLike, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(PostCommentLikeId, CancellationToken);

		// Assert
		response.ShouldSatisfy(PostCommentLikeId, PostCommentLike);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostCommentLikeId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(PostCommentLikeId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostCommentLikeId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(PostCommentLikeId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostCommentLikeId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(PostCommentLikeId, CancellationToken);
	}
}
