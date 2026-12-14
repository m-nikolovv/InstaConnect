using InstaConnect.Follows.Infrastructure.Tests.Features.Common.Builders;

namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class GetUserByIdCacheQueryRepositoryUnitTests : BaseUserInfrastructureQueryUnitTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	private readonly UserCacheQueryRepository _repository;

	public GetUserByIdCacheQueryRepositoryUnitTests()
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(Follower);
		_currentUserQuery = _currentUserQueryBuilder.Build();

		_repository = new(CacheHandler, new UserQueryRepository(Collection));

		Collection.SetupAggregateFluent(FollowerId, _currentUserQuery, Fluent);
		Fluent.SetupMatch(FollowerId, _currentUserQuery);
		Fluent.SetupProjectToFullResponse(FollowerId, _currentUserQuery, ResponseFluent);
		ResponseFluent.SetupFirstOrDefaultAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenResponseIsNotCached()
	{
		// Act
		var response = await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowerId, _currentUserQuery, Follower);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentProjectToFullResponse_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneProjectToFullResponse(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheResponseFluentFirstOrDefaultAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedOneFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerAddAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneAddAsync(Follower, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		var response = await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowerId, _currentUserQuery, Follower);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCollectionAggregateFluent_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedZeroAggregateFluent(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentMatch_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroMatch(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentProjectToFullResponse_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroProjectToFullResponse(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheResponseFluentFirstOrDefaultAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedZeroFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCacheHandlerAddAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(FollowerId, _currentUserQuery, Follower, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedZeroAddAsync(Follower, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		var response = await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentProjectToFullResponse_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneProjectToFullResponse(FollowerId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheResponseFluentFirstOrDefaultAsync_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedOneFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCacheHandlerAddAsync_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedZeroAddAsync(Follower, _currentUserQuery, CancellationToken);
	}
}
