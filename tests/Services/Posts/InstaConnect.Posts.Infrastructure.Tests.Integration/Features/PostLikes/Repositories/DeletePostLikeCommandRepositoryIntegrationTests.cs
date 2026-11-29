using InstaConnect.Posts.Infrastructure.Tests.Features.PostLikes.Utilities;

namespace InstaConnect.Posts.Infrastructure.Tests.Integration.Features.PostLikes.Repositories;

public class DeletePostLikeCommandRepositoryIntegrationTests : BasePostLikeInfrastructureCommandIntegrationTest
{
	public DeletePostLikeCommandRepositoryIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeletePostLikeAsync(
			User,
			Post,
			PostLike,
			CancellationToken);
		await ServiceScope.SetupDeletePostLikeCacheAsync(
			Post,
			PostLike,
			PostLikes,
			PostComments,
			PostCommentLikes,
			CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostLike_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostLike, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(PostLikeId, CancellationToken);

		// Assert
		postLike.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostLike_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostLike, CancellationToken);
		var cachedPostLike = await ServiceScope.GetPostLikeCacheByIdAsync(PostLike, CancellationToken);

		// Assert
		cachedPostLike.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostLike, CancellationToken);
		var cachedPost = await ServiceScope.GetPostCacheByIdAsync(PostLike, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostLike, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(PostLike, PostPostLikeIds, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostLike, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(PostLike, PostPostCommentIds, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostLike, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(PostLike, PostPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}
}
