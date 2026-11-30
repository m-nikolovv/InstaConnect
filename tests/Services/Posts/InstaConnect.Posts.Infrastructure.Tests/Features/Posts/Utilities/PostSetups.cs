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
		public async Task<PostResponse?> GetCacheByIdAsync(
			PostId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			Post post,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(post.Id, post.UserId, cancellationToken);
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

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			Post post,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			Post post,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, post.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			Post post,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, post.UserId, cancellationToken);
		}
	}

}
