namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostComments.Repositories;

public class PostCommentExistsByIdCacheCommandRepositoryUnitTests : BasePostCommentInfrastructureCommandUnitTest
{
	private readonly PostCommentCacheCommandRepository _repository;

	public PostCommentExistsByIdCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostCommentCommandRepository(Collection, IncludeBuilderFactory), CommentCacheHandler);

		Collection.SetupAggregateFluent(PostCommentId, Fluent);
		Fluent.SetupMatch(PostCommentId);
		Fluent.SetupAnyAsync(PostCommentId, PostComment, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(PostCommentId, CancellationToken);

		// Assert
		response.ShouldSatisfy(PostCommentId, PostComment);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostCommentId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(PostCommentId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostCommentId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(PostCommentId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostCommentId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(PostCommentId, CancellationToken);
	}
}
