namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class GetUserByIdCacheQueryRepositoryUnitTests : BaseUserInfrastructureQueryUnitTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	private readonly UserCacheQueryRepository _repository;

	public GetUserByIdCacheQueryRepositoryUnitTests()
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(ParticipantOne);
		_currentUserQuery = _currentUserQueryBuilder.Build();

		_repository = new(CacheHandler, new UserQueryRepository(Collection));

		Collection.SetupAggregateFluent(ParticipantOneId, _currentUserQuery, Fluent);
		Fluent.SetupMatch(ParticipantOneId, _currentUserQuery);
		Fluent.SetupProjectToFullResponse(ParticipantOneId, _currentUserQuery, ResponseFluent);
		ResponseFluent.SetupFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenResponseIsNotCached()
	{
		// Act
		var response = await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, _currentUserQuery, ParticipantOne);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentProjectToFullResponse_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneProjectToFullResponse(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheResponseFluentFirstOrDefaultAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedOneFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerAddAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneAddAsync(ParticipantOne, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		var response = await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, _currentUserQuery, ParticipantOne);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCollectionAggregateFluent_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedZeroAggregateFluent(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentMatch_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroMatch(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentProjectToFullResponse_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroProjectToFullResponse(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheResponseFluentFirstOrDefaultAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedZeroFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCacheHandlerAddAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(ParticipantOneId, _currentUserQuery, ParticipantOne, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedZeroAddAsync(ParticipantOne, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		var response = await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentProjectToFullResponse_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneProjectToFullResponse(ParticipantOneId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheResponseFluentFirstOrDefaultAsync_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedOneFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCacheHandlerAddAsync_WhenUserIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedZeroAddAsync(ParticipantOne, _currentUserQuery, CancellationToken);
	}
}
