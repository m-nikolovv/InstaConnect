using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class GetUserRoleByIdCacheCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleInclude _include;

	private readonly UserRoleCacheCommandRepository _repository;

	public GetUserRoleByIdCacheCommandRepositoryUnitTests()
	{
		_include = IncludeBuilderFactory.Create().WithUser().Build();

		_repository = new(CacheHandler, new UserRoleCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(UserRoleId, Fluent);
		Fluent.SetupInclude(UserRoleId, _include);
		Fluent.SetupMatch(UserRoleId);
		Fluent.SetupFirstOrDefaultAsync(UserRoleId, UserRole, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdAsync(UserRoleId, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleId, UserRole);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(UserRoleId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(UserRoleId, _include);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(UserRoleId);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdAsync(UserRoleId, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(UserRoleId, CancellationToken);
	}
}
