using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;

namespace InstaConnect.Posts.Domain.Tests.Features.Posts.Utilities;

public static class PostSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IPostCommandService GetPostCommandService()
		{
			return serviceProvider.GetRequiredService<IPostCommandService>();
		}

		public IPostQueryService GetPostQueryService()
		{
			return serviceProvider.GetRequiredService<IPostQueryService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IPostCommandService GetPostCommandService()
		{
			return serviceScope.ServiceProvider.GetPostCommandService();
		}

		public IPostQueryService GetPostQueryService()
		{
			return serviceScope.ServiceProvider.GetPostQueryService();
		}

		public async Task SetupAddAsync(
			AddPostCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostAsync(user, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdatePostCommand command,
			User user,
			Post post,
			ICollection<PostImage> postImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdatePostAsync(user, post, postImages, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdatePostCommand command,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdatePostCacheAsync(post, postLikes, postComments, postCommentLikes, command.UserId, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeletePostCommand command,
			ICollection<User> users,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostAsync(users, post, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeletePostCommand command,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCacheAsync(post, postLikes, postComments, postCommentLikes, command.UserId, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetPostByIdQuery query,
			ICollection<User> users,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetPostByIdAsync(users, post, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllPostsQuery query,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostsAsync(users, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task SetupGetAllForUserAsync(
			GetAllPostsForUserQuery query,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostsForUserAsync(users, posts, postLikes, postImages, postComments, postCommentLikes, postCommentImages, cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			UpdatePostCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(command.Id, command.UserId, cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			DeletePostCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(command.Id, command.UserId, cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			GetPostByIdQuery query,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(query.Id, query.CurrentUser.Id, cancellationToken);
		}

		public async Task AddPostCacheAsync(
			UpdatePostCommand command,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheAsync(post, command.UserId, cancellationToken);
		}

		public async Task AddPostCacheAsync(
			DeletePostCommand command,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheAsync(post, command.UserId, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			UpdatePostCommand command,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, command.UserId, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostCommand command,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, command.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			UpdatePostCommand command,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, command.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			DeletePostCommand command,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, command.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			UpdatePostCommand command,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, command.UserId, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostCommand command,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, command.UserId, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			UpdatePostCommand command,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, command.UserId, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			DeletePostCommand command,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, command.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			UpdatePostCommand command,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, command.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			DeletePostCommand command,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, command.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			UpdatePostCommand command,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, command.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			DeletePostCommand command,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, command.UserId, cancellationToken);
		}
	}
}
