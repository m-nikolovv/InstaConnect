using InstaConnect.Posts.Infrastructure.Tests.Features.Posts.Utilities;

namespace InstaConnect.Posts.Infrastructure.Tests.Integration.Features.Posts.Repositories;

public class UpdatePostCommandRepositoryIntegrationTests : BasePostInfrastructureCommandIntegrationTest
{
	public UpdatePostCommandRepositoryIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdatePostAsync(
			Users,
			Post,
			PostImages,
			CancellationToken);
		await ServiceScope.SetupUpdatePostCacheAsync(
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			UserId,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdatePost_WhenCommandIsValid()
	{
		var updatedPost = PostBuilderFactory.Create(User).WithId(PostId).Build();

		// Act
		await Repository.UpdateAsync(updatedPost, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(PostId, CancellationToken);

		// Assert
		post.ShouldSatisfy(updatedPost);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPost_WhenCommandIsValid()
	{
		// Arrange
		var updatedPost = PostBuilderFactory.Create(User).WithId(PostId).Build();

		// Act
		await Repository.UpdateAsync(updatedPost, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(updatedPost, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedPost = PostBuilderFactory.Create(User).WithId(PostId).Build();

		// Act
		await Repository.UpdateAsync(updatedPost, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedPost, PostPostLikeIds, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostComments_WhenCommandIsValid()
	{
		// Arrange
		var updatedPost = PostBuilderFactory.Create(User).WithId(PostId).Build();

		// Act
		await Repository.UpdateAsync(updatedPost, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(updatedPost, PostPostCommentIds, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedPost = PostBuilderFactory.Create(User).WithId(PostId).Build();

		// Act
		await Repository.UpdateAsync(updatedPost, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedPost, PostPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}
}
