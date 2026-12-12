namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.UserRoles.Repositories;

public class DeleteUserRoleCommandRepositoryUnitTests : BaseUserRoleInfrastructureCommandUnitTest
{
	private readonly UserRoleCommandRepository _repository;

	public DeleteUserRoleCommandRepositoryUnitTests()
	{
		_repository = new(Collection, CacheHandler, IncludeBuilderFactory);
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
