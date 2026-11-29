using InstaConnect.Posts.Infrastructure.Tests.Features.PostImages.Utilities;
using InstaConnect.Posts.Infrastructure.Tests.Features.Posts.Utilities;

namespace InstaConnect.Posts.Infrastructure.Tests.Integration.Features.PostImages.Repositories;

public class DeletePostImageCommandRepositoryIntegrationTests : BasePostImageInfrastructureCommandIntegrationTest
{
	public DeletePostImageCommandRepositoryIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeletePostImageAsync(
			User,
			Post,
			PostImage,
			CancellationToken);
		await ServiceScope.SetupDeletePostImageCacheAsync(
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostImage_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostImage, CancellationToken);
		var postImage = await ServiceScope.GetByIdAsync(PostImageId, CancellationToken);

		// Assert
		postImage.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostImage, CancellationToken);
		var cachedPost = await ServiceScope.GetPostCacheByIdAsync(Post, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostImage, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(Post, PostPostLikeIds, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostImage, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(Post, PostPostCommentIds, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(PostImage, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(Post, PostPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}
}
