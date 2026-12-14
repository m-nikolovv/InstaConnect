using InstaConnect.Posts.Infrastructure.Tests.Features.PostComments.Utilities;
using InstaConnect.Posts.Tests.Features.PostComments.Assertions;

namespace InstaConnect.Posts.Infrastructure.Tests.Integration.Features.PostComments.Repositories;

public class UpdatePostCommentCommandRepositoryIntegrationTests : BasePostCommentInfrastructureCommandIntegrationTest
{
	public UpdatePostCommentCommandRepositoryIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdatePostCommentAsync(
			Users,
			Post,
			PostComment,
			PostCommentImages,
			CancellationToken);
		await ServiceScope.SetupUpdatePostCommentCacheAsync(PostComment, PostCommentLikes, UserId, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdatePostComment_WhenCommandIsValid()
	{
		var updatedPostComment = PostCommentBuilderFactory.Create(Post, User).WithCommentId(PostCommentId).Build();

		// Act
		await Repository.UpdateAsync(updatedPostComment, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(PostCommentId, CancellationToken);

		// Assert
		postComment.ShouldSatisfy(updatedPostComment);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostComment_WhenCommandIsValid()
	{
		// Arrange
		var updatedPostComment = PostCommentBuilderFactory.Create(Post, User).WithCommentId(PostCommentId).Build();

		// Act
		await Repository.UpdateAsync(updatedPostComment, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(updatedPostComment, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenCommandIsValid()
	{
		// Arrange
		var updatedPostComment = PostCommentBuilderFactory.Create(Post, User).WithCommentId(PostCommentId).Build();

		// Act
		await Repository.UpdateAsync(updatedPostComment, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(updatedPostComment, PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}
}
