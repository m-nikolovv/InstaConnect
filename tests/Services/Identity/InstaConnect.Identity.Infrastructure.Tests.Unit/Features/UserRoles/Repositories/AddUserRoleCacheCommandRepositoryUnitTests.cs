namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class AddUserRoleCacheCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleCacheCommandRepository _repository;

	public AddUserRoleCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserRoleCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(UserRole, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(UserRole, CancellationToken);
	}
}
