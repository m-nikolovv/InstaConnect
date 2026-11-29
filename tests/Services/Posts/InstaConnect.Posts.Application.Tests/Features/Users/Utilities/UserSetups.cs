using InstaConnect.Posts.Application.Features.Users.Models;
using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Entities;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostImages.Models.Entities;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using InstaConnect.Posts.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Posts.Application.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<User?> GetByIdAsync(
		UserIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserId(id.Id),
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
			AddUserCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
			UpdateUserCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			UpdateUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(request.Id, request.Id, cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			DeleteUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(request.Id, request.Id, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommandRequest request,
			User user,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			ICollection<Post> userPosts,
			ICollection<PostLike> userPostLikes,
			ICollection<PostComment> userPostComments,
			ICollection<PostCommentLike> userPostCommentLikes,
			ICollection<PostLike> userPostsPostLikes,
			ICollection<PostComment> userPostsPostComments,
			ICollection<PostCommentLike> userPostsPostCommentsPostCommentLikes,
			ICollection<PostCommentLike> userPostCommentsPostCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommandRequest request,
			User user,
			ICollection<Post> userPosts,
			ICollection<PostLike> userPostLikes,
			ICollection<PostComment> userPostComments,
			ICollection<PostCommentLike> userPostCommentLikes,
			ICollection<PostLike> userPostsPostLikes,
			ICollection<PostComment> userPostsPostComments,
			ICollection<PostCommentLike> userPostsPostCommentsPostCommentLikes,
			ICollection<PostCommentLike> userPostCommentsPostCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostResponse>> GetPostCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<PostId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostResponse>> GetPostCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<PostId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task AddPostCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<Post> posts,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheRangeAsync(posts, request.Id, cancellationToken);
		}

		public async Task AddPostCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<Post> posts,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheRangeAsync(posts, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, request.Id, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, request.Id, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, request.Id, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.Id, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.Id, cancellationToken);
		}
	}
}
