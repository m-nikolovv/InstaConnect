using InstaConnect.Follows.Infrastructure.Tests.Features.Users.Utilities;
using InstaConnect.Follows.Tests.Features.Users.Assertions;

namespace InstaConnect.Follows.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class UpdateUserCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	public UpdateUserCommandRepositoryIntegrationTests(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(User, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			User,
			UserFollowFollowers,
			UserFollowFollowings,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldSatisfy(updatedUser);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(updatedUser, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetFollowCacheByIdRangeAsync(updatedUser, UserFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetFollowCacheByIdRangeAsync(updatedUser, UserFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}
}
