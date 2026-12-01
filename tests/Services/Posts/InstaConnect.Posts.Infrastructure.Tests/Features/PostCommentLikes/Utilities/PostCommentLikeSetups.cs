using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Posts.Infrastructure.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<PostCommentLikeResponse?> GetCacheByIdAsync(
			PostCommentLike postCommentLike,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(postCommentLike.Id, postCommentLike.Id.UserId, cancellationToken);
		}

		public async Task<PostCommentLikeResponse?> GetCacheByIdAsync(
			PostCommentLikeId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			PostCommentLike postCommentLike,
			PostCommentId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, postCommentLike.Id.UserId, cancellationToken);
		}

		public async Task SetupAddPostCommentLikeCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentLikeCacheAsync(postComment, postCommentLikes, postComment.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			PostCommentLike postCommentLike,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, postCommentLike.Id.UserId, cancellationToken);
		}

		public async Task SetupDeletePostCommentLikeCacheAsync(
			PostComment postComment,
			PostCommentLike postCommentLike,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentLikeCacheAsync(postComment, postCommentLike, postCommentLikes, postCommentLike.Id.UserId, cancellationToken);
		}
	}

}
