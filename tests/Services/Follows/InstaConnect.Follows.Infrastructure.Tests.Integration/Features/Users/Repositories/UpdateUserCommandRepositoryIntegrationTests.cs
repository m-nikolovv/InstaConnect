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
		await ServiceScope.SetupUpdateUserAsync(Followers, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			Follower,
			Follows,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = FollowerBuilderFactory.Create().WithId(FollowerId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

		// Assert
		user.ShouldSatisfy(updatedUser);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = FollowerBuilderFactory.Create().WithId(FollowerId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(updatedUser, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = FollowerBuilderFactory.Create().WithId(FollowerId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = FollowerBuilderFactory.Create().WithId(FollowerId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}
}
