using InstaConnect.Posts.Application.Features.PostCommentLikes.Models;
using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Entities;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostImages.Models.Entities;

namespace InstaConnect.Posts.Application.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<PostCommentLike?> GetByIdAsync(
			PostCommentLikeIdCommandResponse id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new PostCommentLikeId(
					new(
						new(id.Id),
						id.CommentId),
					new(id.UserId)),
				cancellationToken);
		}

		public async Task<PostCommentLike?> GetByIdAsync(
			AddPostCommentLikeCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostCommentLikeResponse?> GetCacheByIdAsync(
			DeletePostCommentLikeCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentLikeId(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.UserId)), new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostCommentLikeResponse?> GetCacheByIdAsync(
			GetPostCommentLikeByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentLikeId(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.UserId)), new UserId(request.CurrentUserId), cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			AddPostCommentLikeCommandRequest request,
			PostCommentId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			DeletePostCommentLikeCommandRequest request,
			PostCommentId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.UserId), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddPostCommentLikeCommandRequest request,
			User user,
			Post post,
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentLikeAsync(user, post, postComment, cancellationToken);
		}

		public async Task SetupAddCacheAsync(
			AddPostCommentLikeCommandRequest request,
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentLikeCacheAsync(postComment, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheAsync(
			AddPostCommentLikeCommandRequest request,
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheAsync(postComment, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheAsync(
			DeletePostCommentLikeCommandRequest request,
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheAsync(postComment, request.UserId, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeletePostCommentLikeCommandRequest request,
			User user,
			Post post,
			PostComment postComment,
			PostCommentLike postCommentLike,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentLikeAsync(user, post, postComment, postCommentLike, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeletePostCommentLikeCommandRequest request,
			PostComment postComment,
			PostCommentLike postCommentLike,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentLikeCacheAsync(postComment, postCommentLike, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheAsync(
			DeletePostCommentLikeCommandRequest request,
			PostCommentLike postCommentLike,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheAsync(postCommentLike, request.UserId, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllPostCommentLikesQueryRequest request,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostCommentLikesAsync(users, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupGetAllForUserAsync(
			GetAllPostCommentLikesForUserQueryRequest request,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostCommentLikesForUserAsync(users, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetPostCommentLikeByIdQueryRequest request,
			ICollection<User> users,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetPostCommentLikeByIdAsync(users, post, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			AddPostCommentLikeCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostCommentLikeCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			AddPostCommentLikeCommandRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			DeletePostCommentLikeCommandRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.UserId, cancellationToken);
		}
	}
}
