namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Follows.Repositories;

public class GetFollowByIdCacheCommandRepositoryUnitTests : BaseFollowInfrastructureCommandUnitTest
{
	private readonly FollowInclude _include;

	private readonly FollowCacheCommandRepository _repository;

	public GetFollowByIdCacheCommandRepositoryUnitTests()
	{
		_include = IncludeBuilderFactory.Create().WithFollower().WithFollowing().Build();

		_repository = new(CacheHandler, new FollowCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(FollowId, Fluent);
		Fluent.SetupInclude(FollowId, _include);
		Fluent.SetupMatch(FollowId);
		Fluent.SetupFirstOrDefaultAsync(FollowId, Follow, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdAsync(FollowId, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowId, Follow);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(FollowId, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(FollowId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(FollowId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(FollowId, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(FollowId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(FollowId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(FollowId, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(FollowId, CancellationToken);
	}
}
