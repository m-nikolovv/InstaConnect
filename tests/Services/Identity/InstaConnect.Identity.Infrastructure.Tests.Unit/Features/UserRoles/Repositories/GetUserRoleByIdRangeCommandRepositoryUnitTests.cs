namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class GetUserRoleByIdRangeCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleCommandRepository _repository;

	public GetUserRoleByIdRangeCommandRepositoryUnitTests()
	{
		_repository = new(Collection, CacheHandler, IncludeBuilderFactory);

		Collection.SetupAggregateFluent(UserRoleIds, Fluent);
		Fluent.SetupMatch(UserRoleIds);
		Fluent.SetupToListAsync(UserRoleIds, UserRoles, CancellationToken);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByIdRangeAsync(UserRoleIds, CancellationToken);

		// Assert
		response.ShouldSatisfy(UserRoleIds, UserRoles);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(UserRoleIds, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(UserRoleIds);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(UserRoleIds, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(UserRoleIds);
	}

	[Fact]
	public async Task GetByIdRangeAsync_ShouldCallTheFluentToListAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByIdRangeAsync(UserRoleIds, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneToListAsync(UserRoleIds, CancellationToken);
	}
}
