namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class GetUserByIdQueryRepositoryUnitTests : BaseUserInfrastructureQueryUnitTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	private readonly UserQueryRepository _repository;

	public GetUserByIdQueryRepositoryUnitTests()
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(ParticipantOne);
		_currentUserQuery = _currentUserQueryBuilder.Build();

		_repository = new(Collection);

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
}
