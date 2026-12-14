using InstaConnect.Posts.Infrastructure.Tests.Features.Users.Utilities;
using InstaConnect.Posts.Tests.Features.Users.Assertions;

namespace InstaConnect.Posts.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class UpdateUserCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	public UpdateUserCommandRepositoryIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(Users, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			User,
			Posts,
			PostLikes,
			PostComments,
			PostCommentLikes,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandIsValid()
	{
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
		var cachedUser = await ServiceScope.GetCacheByIdAsync(updatedUser, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPosts_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostComments_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostCommentLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostsPostLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostsPostComments_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = UserBuilderFactory.Create().WithId(UserId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}
}
