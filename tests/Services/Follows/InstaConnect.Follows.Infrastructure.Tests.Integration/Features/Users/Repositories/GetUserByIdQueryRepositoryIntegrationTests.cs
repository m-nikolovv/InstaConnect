using InstaConnect.Follows.Infrastructure.Tests.Features.Common.Builders;
using InstaConnect.Follows.Infrastructure.Tests.Features.Users.Utilities;

namespace InstaConnect.Follows.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class GetUserByIdQueryRepositoryIntegrationTests : BaseUserInfrastructureQueryIntegrationTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	public GetUserByIdQueryRepositoryIntegrationTests(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(Follower);
		_currentUserQuery = _currentUserQueryBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetUserByIdAsync(Follower, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Follower, CancellationToken);

		// Act
		var response = await Repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await Repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowerId, _currentUserQuery, Follower);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = FollowerIdBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(id, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, _currentUserQuery, Follower);
	}

	[Theory]
	[UserIdNullData]
	[UserIdEmptyData]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var currentUserQuery = _currentUserQueryBuilder.WithCurrentUserId(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(FollowerId, currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(FollowerId, currentUserQuery, Follower);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCacheUser_WhenQueryIsValid()
	{
		// Act
		await Repository.GetByIdAsync(FollowerId, _currentUserQuery, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, _currentUserQuery, CancellationToken);

		// Assert
		cachedUser.ShouldSatisfy(FollowerId, _currentUserQuery, Follower);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldCacheUser_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = FollowerIdBuilder.WithId(transformer).Build();

		// Act
		await Repository.GetByIdAsync(id, _currentUserQuery, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(id, _currentUserQuery, CancellationToken);

		// Assert
		cachedUser.ShouldSatisfy(id, _currentUserQuery, Follower);
	}

	[Theory]
	[UserIdNullData]
	[UserIdEmptyData]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldCacheUser_WhenQueryAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var currentUserQuery = _currentUserQueryBuilder.WithCurrentUserId(transformer).Build();

		// Act
		await Repository.GetByIdAsync(FollowerId, currentUserQuery, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, currentUserQuery, CancellationToken);

		// Assert
		cachedUser.ShouldSatisfy(FollowerId, currentUserQuery, Follower);
	}
}
