namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.PostLikes.Repositories;

public class GetPostLikeByIdRangeCacheCommandRepositoryUnitTests : BasePostLikeInfrastructureCommandUnitTest
{
	private readonly PostLikeInclude _include;

	private readonly PostLikeCacheCommandRepository _repository;

	public GetPostLikeByIdRangeCacheCommandRepositoryUnitTests()
	{
		_include = IncludeBuilderFactory.Create().WithUser().WithPost().Build();

		_repository = new(CacheHandler, new PostLikeCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(PostLikeIds, Fluent);
		Fluent.SetupInclude(PostLikeIds, _include);
		Fluent.SetupMatch(PostLikeIds);
		Fluent.SetupToListAsync(PostLikeIds, PostLikes, CancellationToken);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdRangeAsync(PostLikeIds, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(PostLikeIds, PostLikes);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(PostLikeIds, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(PostLikeIds);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(PostLikeIds, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(PostLikeIds, _include);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(PostLikeIds, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(PostLikeIds);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheFluentToListAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(PostLikeIds, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneToListAsync(PostLikeIds, CancellationToken);
	}
}
