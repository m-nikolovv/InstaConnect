using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Posts.Infrastructure.Tests.Features.Posts.Utilities;

public static class PostSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<PostResponse?> GetPostCacheByIdAsync(
			PostId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task<PostResponse?> GetPostCacheByIdAsync(
			Post post,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdAsync(post, post.UserId, cancellationToken);
		}

		public async Task SetupUpdatePostCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdatePostCacheAsync(post, postLikes, postComments, postCommentLikes, post.UserId, cancellationToken);
		}

		public async Task SetupDeletePostCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCacheAsync(post, postLikes, postComments, postCommentLikes, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			Post post,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			Post post,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			Post post,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, post.UserId, cancellationToken);
		}
	}

}
