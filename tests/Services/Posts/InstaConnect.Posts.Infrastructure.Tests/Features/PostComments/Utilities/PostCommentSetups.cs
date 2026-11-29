using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Posts.Infrastructure.Tests.Features.PostComments.Utilities;

public static class PostCommentSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<PostCommentResponse?> GetPostCommentCacheByIdAsync(
			PostCommentId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task<PostCommentResponse?> GetPostCommentCacheByIdAsync(
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdAsync(postComment, postComment.UserId, cancellationToken);
		}

		public async Task<PostResponse?> GetPostCacheByIdAsync(
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdAsync(postComment, postComment.UserId, cancellationToken);
		}

		public async Task SetupAddPostCommentCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentCacheAsync(post, postLikes, postComments, postCommentLikes, post.UserId, cancellationToken);
		}

		public async Task SetupUpdatePostCommentCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdatePostCommentCacheAsync(postComment, postCommentLikes, postComment.UserId, cancellationToken);
		}

		public async Task SetupDeletePostCommentCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentCacheAsync(post, postLikes, postComments, postCommentLikes, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			PostComment postComment,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, postComment.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			PostComment postComment,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, postComment.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			PostComment postComment,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, postComment.UserId, cancellationToken);
		}
	}
}
