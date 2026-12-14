using InstaConnect.Posts.Tests.Features.Posts.Assertions;

namespace InstaConnect.Posts.Infrastructure.Tests.Unit.Features.Posts.Repositories;

public class PostExistsByIdCacheQueryRepositoryUnitTests : BasePostInfrastructureQueryUnitTest
{
	private readonly PostCacheQueryRepository _repository;

	public PostExistsByIdCacheQueryRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new PostQueryRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(PostId, Fluent);
		Fluent.SetupMatch(PostId);
		Fluent.SetupAnyAsync(PostId, Post, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await _repository.ExistsByIdAsync(PostId, CancellationToken);

		// Assert
		response.ShouldSatisfy(PostId, Post);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostId, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(PostId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentMatch_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostId, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(PostId);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldCallTheFluentAnyAsync_WhenQueryIsValid()
	{
		// Act
		await _repository.ExistsByIdAsync(PostId, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneAnyAsync(PostId, CancellationToken);
	}
}
