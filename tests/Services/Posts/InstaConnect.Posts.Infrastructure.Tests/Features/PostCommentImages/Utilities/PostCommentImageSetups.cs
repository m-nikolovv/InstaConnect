using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Posts.Infrastructure.Tests.Features.PostCommentImages.Utilities;

public static class PostCommentImageSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task SetupAddPostCommentImageCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentImageCacheAsync(postComment, postCommentLikes, postComment.UserId, cancellationToken);
		}

		public async Task SetupDeletePostCommentImageCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentImageCacheAsync(postComment, postCommentLikes, postComment.UserId, cancellationToken);
		}
	}
}
