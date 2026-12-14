using InstaConnect.Identity.Infrastructure.Tests.Features.Common.Builders;
using InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Repositories;

public class GetUserRoleByIdQueryRepositoryIntegrationTests : BaseUserRoleInfrastructureQueryIntegrationTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	public GetUserRoleByIdQueryRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(User);
		_currentUserQuery = _currentUserQueryBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetUserRoleByIdAsync(User, UserRole, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(UserRole, CancellationToken);

		// Act
		var response = await Repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await Repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, _currentUserQuery, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = UserRoleIdBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(id, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, _currentUserQuery, UserRole);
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
		var response = await Repository.GetByIdAsync(UserRoleId, currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, currentUserQuery, UserRole);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCacheUserRole_WhenQueryIsValid()
	{
		// Act
		await Repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		cachedUserRole.ShouldSatisfy(UserRoleId, _currentUserQuery, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldCacheUserRole_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = UserRoleIdBuilder.WithId(transformer).Build();

		// Act
		await Repository.GetByIdAsync(id, _currentUserQuery, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(id, _currentUserQuery, CancellationToken);

		// Assert
		cachedUserRole.ShouldSatisfy(id, _currentUserQuery, UserRole);
	}

	[Theory]
	[UserIdNullData]
	[UserIdEmptyData]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldCacheUserRole_WhenQueryAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var currentUserQuery = _currentUserQueryBuilder.WithCurrentUserId(transformer).Build();

		// Act
		await Repository.GetByIdAsync(UserRoleId, currentUserQuery, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, currentUserQuery, CancellationToken);

		// Assert
		cachedUserRole.ShouldSatisfy(UserRoleId, currentUserQuery, UserRole);
	}
}
