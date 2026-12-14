using InstaConnect.Chats.Infrastructure.Tests.Features.Users.Utilities;

namespace InstaConnect.Chats.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class GetUserByIdQueryRepositoryIntegrationTests : BaseUserInfrastructureQueryIntegrationTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	public GetUserByIdQueryRepositoryIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(ParticipantOne);
		_currentUserQuery = _currentUserQueryBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetUserByIdAsync(ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(ParticipantOne, CancellationToken);

		// Act
		var response = await Repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await Repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, _currentUserQuery, ParticipantOne);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = ParticipantOneIdBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(id, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, _currentUserQuery, ParticipantOne);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var currentUserQuery = _currentUserQueryBuilder.WithCurrentUserId(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(ParticipantOneId, currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, currentUserQuery, ParticipantOne);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCacheUser_WhenQueryIsValid()
	{
		// Act
		await Repository.GetByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, _currentUserQuery, CancellationToken);

		// Assert
		cachedUser.ShouldSatisfy(ParticipantOneId, _currentUserQuery, ParticipantOne);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldCacheUser_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = ParticipantOneIdBuilder.WithId(transformer).Build();

		// Act
		await Repository.GetByIdAsync(id, _currentUserQuery, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(id, _currentUserQuery, CancellationToken);

		// Assert
		cachedUser.ShouldSatisfy(id, _currentUserQuery, ParticipantOne);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldCacheUser_WhenQueryAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var currentUserQuery = _currentUserQueryBuilder.WithCurrentUserId(transformer).Build();

		// Act
		await Repository.GetByIdAsync(ParticipantOneId, currentUserQuery, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, currentUserQuery, CancellationToken);

		// Assert
		cachedUser.ShouldSatisfy(ParticipantOneId, currentUserQuery, ParticipantOne);
	}
}
