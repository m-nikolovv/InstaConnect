using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Posts.Infrastructure.Tests.Features.PostLikes.Utilities;

public static class PostLikeSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<PostLikeResponse?> GetPostLikeCacheByIdAsync(
			PostLike postLike,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdAsync(postLike.Id, postLike.Id.UserId, cancellationToken);
		}

		public async Task<PostLikeResponse?> GetPostLikeCacheByIdAsync(
			PostLikeId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task<PostResponse?> GetPostCacheByIdAsync(
			PostLike postLike,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdAsync(postLike.Id.Id, postLike.Id.UserId, cancellationToken);
		}

		public async Task SetupAddPostLikeCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostLikeCacheAsync(post, postLikes, postComments, postCommentLikes, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			PostLike postLike,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, postLike.Id.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			PostLike postLike,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, postLike.Id.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			PostLike postLike,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, postLike.Id.UserId, cancellationToken);
		}

		public async Task SetupDeletePostLikeCacheAsync(
			Post post,
			PostLike postLike,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostLikeCacheAsync(post, postLike, postLikes, postComments, postCommentLikes, postLike.Id.UserId, cancellationToken);
		}
	}

}
