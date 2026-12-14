namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostLikes.Repositories;

public class GetPostLikeByIdCacheCommandRepositoryUnitTests : BasePostLikeInfrastructureCommandUnitTest
{
	private readonly PostLikeInclude _include;

	private readonly PostLikeCacheCommandRepository _repository;

	public GetPostLikeByIdCacheCommandRepositoryUnitTests()
	{
		_include = IncludeBuilderFactory.Create().WithUser().WithPost().Build();

		_repository = new(CacheHandler, new PostLikeCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(PostLikeId, Fluent);
		Fluent.SetupInclude(PostLikeId, _include);
		Fluent.SetupMatch(PostLikeId);
		Fluent.SetupFirstOrDefaultAsync(PostLikeId, PostLike, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdAsync(PostLikeId, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(PostLikeId, PostLike);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(PostLikeId, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(PostLikeId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(PostLikeId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(PostLikeId, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(PostLikeId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(PostLikeId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(PostLikeId, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(PostLikeId, CancellationToken);
	}
}
