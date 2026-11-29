using InstaConnect.Posts.Domain.Features.Users.Abstractions;
using InstaConnect.Posts.Domain.Features.Users.Models.Responses;
using InstaConnect.Posts.Infrastructure.Features.Users.Abstractions;

namespace InstaConnect.Posts.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserQueryRepository GetUserQueryRepository()
		{
			return serviceProvider.GetRequiredService<IUserQueryRepository>();
		}

		public IUserCommandRepository GetUserCommandRepository()
		{
			return serviceProvider.GetRequiredService<IUserCommandRepository>();
		}

		public IUserIncludeBuilderFactory GetUserIncludeBuilderFactory()
		{
			return serviceProvider.GetRequiredService<IUserIncludeBuilderFactory>();
		}

		public IUserCollection GetUserCollection()
		{
			return serviceProvider.GetRequiredService<IUserCollection>();
		}

		public IUserCacheHandler GetUserCacheHandler()
		{
			return serviceProvider.GetRequiredService<IUserCacheHandler>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserQueryRepository GetUserQueryRepository()
		{
			return serviceScope.ServiceProvider.GetUserQueryRepository();
		}

		public IUserCommandRepository GetUserCommandRepository()
		{
			return serviceScope.ServiceProvider.GetUserCommandRepository();
		}

		public IUserIncludeBuilderFactory GetUserIncludeBuilderFactory()
		{
			return serviceScope.ServiceProvider.GetUserIncludeBuilderFactory();
		}

		public IUserCacheHandler GetUserCacheHandler()
		{
			return serviceScope.ServiceProvider.GetUserCacheHandler();
		}

		public async Task<User?> GetByIdAsync(
			UserId id,
			CancellationToken cancellationToken)
		{
			var include = serviceScope.GetUserIncludeBuilderFactory().Create().WithPosts().WithPostLikes().WithPostComments().WithPostCommentLikes().Build();

			return (await serviceScope.GetUserCommandRepository().GetByIdAsync(id, include, cancellationToken)).SetPosts().SetPostLikes().SetPostComments().SetPostCommentLikes();
		}

		public async Task AddAsync(
			User user,
			CancellationToken cancellationToken)
		{
			var userRepository = serviceScope.GetUserCommandRepository();

			await userRepository.AddAsync(user, cancellationToken);
		}

		public async Task AddRangeAsync(
			ICollection<User> users,
			CancellationToken cancellationToken)
		{
			var userRepository = serviceScope.GetUserCommandRepository();

			await userRepository.AddRangeAsync(users, cancellationToken);
		}

		public async Task DeleteAsync(
			User user,
			CancellationToken cancellationToken)
		{
			var cacheHandler = serviceScope.GetUserCacheHandler();
			var userRepository = serviceScope.GetUserCommandRepository();

			await userRepository.DeleteAsync(user, cancellationToken);
			await cacheHandler.DeleteAsync(user.Id, cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			string id,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			var cacheHandler = serviceScope.GetUserCacheHandler();

			return await cacheHandler.GetByIdAsync(new(id), new(currentUserId), cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			UserId id,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			var cacheHandler = serviceScope.GetUserCacheHandler();

			return await cacheHandler.GetByIdAsync(id, currentUserId, cancellationToken);
		}

		public async Task SetupDeleteUserAsync(
			User user,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddRangeAsync(posts, cancellationToken);
			await serviceScope.AddRangeAsync(postLikes, cancellationToken);
			await serviceScope.AddRangeAsync(postImages, cancellationToken);
			await serviceScope.AddRangeAsync(postComments, cancellationToken);
			await serviceScope.AddRangeAsync(postCommentLikes, cancellationToken);
			await serviceScope.AddRangeAsync(postCommentImages, cancellationToken);
		}

		public async Task SetupDeleteUserCacheAsync(
			User user,
			ICollection<Post> userPosts,
			ICollection<PostLike> userPostLikes,
			ICollection<PostComment> userPostComments,
			ICollection<PostCommentLike> userPostCommentLikes,
			ICollection<PostLike> userPostsPostLikes,
			ICollection<PostComment> userPostsPostComments,
			ICollection<PostCommentLike> userPostsPostCommentsPostCommentLikes,
			ICollection<PostCommentLike> userPostCommentsPostCommentLikes,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, currentUserId, cancellationToken);
			await serviceScope.AddPostCacheRangeAsync(userPosts, currentUserId, cancellationToken);
			await serviceScope.AddPostLikeCacheRangeAsync(userPostLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentCacheRangeAsync(userPostComments, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(userPostCommentLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostLikeCacheRangeAsync(userPostsPostLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentCacheRangeAsync(userPostsPostComments, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(userPostsPostCommentsPostCommentLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(userPostCommentsPostCommentLikes, currentUserId, cancellationToken);
		}

		public async Task SetupDeleteUserCacheAsync(
			User user,
			ICollection<Post> userPosts,
			ICollection<PostLike> userPostLikes,
			ICollection<PostComment> userPostComments,
			ICollection<PostCommentLike> userPostCommentLikes,
			ICollection<PostLike> userPostsPostLikes,
			ICollection<PostComment> userPostsPostComments,
			ICollection<PostCommentLike> userPostsPostCommentsPostCommentLikes,
			ICollection<PostCommentLike> userPostCommentsPostCommentLikes,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, currentUserId.Id, cancellationToken);
		}

		public async Task SetupGetUserByIdAsync(
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
		}

		public async Task SetupUpdateUserAsync(
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
		}

		public async Task SetupUpdateUserCacheAsync(
			User user,
			ICollection<Post> userPosts,
			ICollection<PostLike> userPostLikes,
			ICollection<PostComment> userPostComments,
			ICollection<PostCommentLike> userPostCommentLikes,
			ICollection<PostLike> userPostsPostLikes,
			ICollection<PostComment> userPostsPostComments,
			ICollection<PostCommentLike> userPostsPostCommentsPostCommentLikes,
			ICollection<PostCommentLike> userPostCommentsPostCommentLikes,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, currentUserId, cancellationToken);
			await serviceScope.AddPostCacheRangeAsync(userPosts, currentUserId, cancellationToken);
			await serviceScope.AddPostLikeCacheRangeAsync(userPostLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentCacheRangeAsync(userPostComments, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(userPostCommentLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostLikeCacheRangeAsync(userPostsPostLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentCacheRangeAsync(userPostsPostComments, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(userPostsPostCommentsPostCommentLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(userPostCommentsPostCommentLikes, currentUserId, cancellationToken);
		}

		public async Task SetupUpdateUserCacheAsync(
			User user,
			ICollection<Post> userPosts,
			ICollection<PostLike> userPostLikes,
			ICollection<PostComment> userPostComments,
			ICollection<PostCommentLike> userPostCommentLikes,
			ICollection<PostLike> userPostsPostLikes,
			ICollection<PostComment> userPostsPostComments,
			ICollection<PostCommentLike> userPostsPostCommentsPostCommentLikes,
			ICollection<PostCommentLike> userPostCommentsPostCommentLikes,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, currentUserId.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			User user,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			var cacheHandler = serviceScope.GetUserCacheHandler();

			await cacheHandler.AddAsync(user.ToFullResponse(), new(currentUserId), cancellationToken);
		}

		public async Task AddUserCacheAsync(
			User user,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, currentUserId.Id, cancellationToken);
		}
	}
}
