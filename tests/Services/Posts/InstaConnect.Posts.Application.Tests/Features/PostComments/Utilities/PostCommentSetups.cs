using InstaConnect.Posts.Application.Features.PostComments.Models;
using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Entities;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostImages.Models.Entities;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;

namespace InstaConnect.Posts.Application.Tests.Features.PostComments.Utilities;

public static class PostCommentSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<PostComment?> GetByIdAsync(
		PostCommentIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new PostCommentId(
							   new(id.Id),
							   id.CommentId),
				cancellationToken);
		}

		public async Task<PostComment?> GetByIdAsync(
			AddPostCommentCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostComment?> GetByIdAsync(
			UpdatePostCommentCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task SetupAddAsync(
			AddPostCommentCommandRequest request,
			User user,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentAsync(user, post, cancellationToken);
		}

		public async Task SetupAddCacheAsync(
			AddPostCommentCommandRequest request,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentCacheAsync(post, postLikes, postComments, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdatePostCommentCommandRequest request,
			User user,
			Post post,
			PostComment postComment,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdatePostCommentAsync(user, post, postComment, postCommentImages, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdatePostCommentCommandRequest request,
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdatePostCommentCacheAsync(postComment, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeletePostCommentCommandRequest request,
			ICollection<User> users,
			Post post,
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentAsync(users, post, postComment, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeletePostCommentCommandRequest request,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentCacheAsync(post, postLikes, postComments, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetPostCommentByIdQueryRequest request,
			ICollection<User> users,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetPostCommentByIdAsync(users, post, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllPostCommentsQueryRequest request,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostCommentsAsync(users, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupGetAllForUserAsync(
			GetAllPostCommentsForUserQueryRequest request,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostCommentsForUserAsync(users, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			UpdatePostCommentCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			DeletePostCommentCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			GetPostCommentByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.CurrentUserId), cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			AddPostCommentCommandRequest request,
			PostId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			DeletePostCommentCommandRequest request,
			PostId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.UserId), cancellationToken);
		}

		public async Task AddPostCommentCacheAsync(
			UpdatePostCommentCommandRequest request,
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheAsync(postComment, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheAsync(
			DeletePostCommentCommandRequest request,
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheAsync(postComment, request.UserId, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			AddPostCommentCommandRequest request,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostCommentCommandRequest request,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			AddPostCommentCommandRequest request,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			DeletePostCommentCommandRequest request,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			AddPostCommentCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			UpdatePostCommentCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostCommentCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			UpdatePostCommentCommandRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			DeletePostCommentCommandRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.UserId, cancellationToken);
		}
	}
}
