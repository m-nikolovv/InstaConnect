namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class DeleteUserRoleCacheCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleCacheCommandRepository _repository;

	public DeleteUserRoleCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserRoleCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCollectionDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(UserRole, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteAsync(UserRole, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheCacheHandlerDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteAsync(UserRole, CancellationToken);

		// Assert
		await CacheHandler.ShouldHaveReceivedOneDeleteAsync(UserRole, CancellationToken);
	}
}
