using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;

namespace InstaConnect.Posts.Domain.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserCommandService GetUserCommandService()
		{
			return serviceProvider.GetRequiredService<IUserCommandService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserCommandService GetUserCommandService()
		{
			return serviceScope.ServiceProvider.GetUserCommandService();
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			UpdateUserCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id, command.Id, cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			DeleteUserCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id, command.Id, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommand command,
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
			DeleteUserCommand command,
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
			await serviceScope.SetupDeleteUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, command.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommand command,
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
			await serviceScope.SetupUpdateUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostResponse>> GetPostCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<PostId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostResponse>> GetPostCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<PostId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddPostCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<Post> posts,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheRangeAsync(posts, command.Id, cancellationToken);
		}

		public async Task AddPostCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<Post> posts,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheRangeAsync(posts, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, command.Id, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, command.Id, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, command.Id, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, command.Id, cancellationToken);
		}
	}
}
