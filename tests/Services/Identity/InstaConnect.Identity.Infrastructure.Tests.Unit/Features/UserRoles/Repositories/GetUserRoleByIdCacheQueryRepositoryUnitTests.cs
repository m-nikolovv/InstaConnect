using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Infrastructure.Tests.Features.Common.Builders;

namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class GetUserRoleByIdCacheQueryRepositoryUnitTests : BaseUserRoleInfrastructureQueryUnitTest
{
	private readonly CurrentUserQueryBuilderFactory _currentUserQueryBuilderFactory;
	private readonly CurrentUserQueryBuilder _currentUserQueryBuilder;
	private readonly CurrentUserQuery _currentUserQuery;

	private readonly UserRoleInclude _include;

	private readonly UserRoleCacheQueryRepository _repository;

	public GetUserRoleByIdCacheQueryRepositoryUnitTests()
	{
		_currentUserQueryBuilderFactory = new();
		_currentUserQueryBuilder = _currentUserQueryBuilderFactory.Create(User);
		_currentUserQuery = _currentUserQueryBuilder.Build();

		_include = IncludeBuilderFactory.Create().WithUser().Build();

		_repository = new(CacheHandler, new UserRoleQueryRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(UserRoleId, _currentUserQuery, Fluent);
		Fluent.SetupInclude(UserRoleId, _currentUserQuery, _include);
		Fluent.SetupMatch(UserRoleId, _currentUserQuery);
		Fluent.SetupProjectToFullResponse(UserRoleId, _currentUserQuery, ResponseFluent);
		ResponseFluent.SetupFirstOrDefaultAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenResponseIsNotCached()
	{
		// Act
		var response = await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, _currentUserQuery, UserRole);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(UserRoleId, _currentUserQuery, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentProjectToFullResponse_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneProjectToFullResponse(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheResponseFluentFirstOrDefaultAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedOneFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerAddAsync_WhenResponseIsNotCached()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneAddAsync(UserRole, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		var response = await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, _currentUserQuery, UserRole);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCollectionAggregateFluent_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedZeroAggregateFluent(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentInclude_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroInclude(UserRoleId, _currentUserQuery, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentMatch_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroMatch(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheFluentProjectToFullResponse_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedZeroProjectToFullResponse(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheResponseFluentFirstOrDefaultAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedZeroFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCacheHandlerAddAsync_WhenResponseIsCached()
	{
		// Arrange
		CacheHandler.SetupGetByIdAsync(UserRoleId, _currentUserQuery, UserRole, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedZeroAddAsync(UserRole, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		var response = await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCacheHandlerGetByIdAsync_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneGetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(UserRoleId, _currentUserQuery, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentProjectToFullResponse_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneProjectToFullResponse(UserRoleId, _currentUserQuery);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheResponseFluentFirstOrDefaultAsync_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await ResponseFluent.ShouldHaveReceivedOneFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldNotCallTheCacheHandlerAddAsync_WhenUserRoleIsNotFound()
	{
		// Arrange
		ResponseFluent.RemoveFirstOrDefaultAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Act
		await _repository.GetByIdAsync(UserRoleId, _currentUserQuery, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedZeroAddAsync(UserRole, _currentUserQuery, CancellationToken);
	}
}
