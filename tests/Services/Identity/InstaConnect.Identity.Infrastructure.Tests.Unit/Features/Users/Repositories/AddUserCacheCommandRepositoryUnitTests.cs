namespace InstaConnect.Identity.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class AddUserCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly UserCacheCommandRepository _repository;

	public AddUserCacheCommandRepositoryUnitTests()
	{
		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheCollectionAddAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.AddAsync(User, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneAddAsync(User, CancellationToken);
	}
}
