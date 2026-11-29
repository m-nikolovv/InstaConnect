using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using InstaConnect.Posts.Domain.Features.Users.Models.Responses;
using InstaConnect.Posts.Infrastructure.Features.Users.EventHandlers;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Posts.Infrastructure.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public UserAddedEventHandler GetUserAddedEventHandler()
		{
			return serviceProvider.GetRequiredService<UserAddedEventHandler>();
		}

		public UserUpdatedEventHandler GetUserUpdatedEventHandler()
		{
			return serviceProvider.GetRequiredService<UserUpdatedEventHandler>();
		}

		public UserDeletedEventHandler GetUserDeletedEventHandler()
		{
			return serviceProvider.GetRequiredService<UserDeletedEventHandler>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public UserAddedEventHandler GetUserAddedEventHandler()
		{
			return serviceScope.ServiceProvider.GetUserAddedEventHandler();
		}

		public UserUpdatedEventHandler GetUserUpdatedEventHandler()
		{
			return serviceScope.ServiceProvider.GetUserUpdatedEventHandler();
		}

		public UserDeletedEventHandler GetUserDeletedEventHandler()
		{
			return serviceScope.ServiceProvider.GetUserDeletedEventHandler();
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			User user,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(user.Id, user.Id, cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			UserId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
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
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, user.Id, cancellationToken);
		}

		public async Task<ICollection<PostResponse>> GetPostCacheByIdRangeAsync(
			User user,
			IEnumerable<PostId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCacheByIdRangeAsync(ids, user.Id, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetPostLikeCacheByIdRangeAsync(
			User user,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostLikeCacheByIdRangeAsync(ids, user.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetPostCommentCacheByIdRangeAsync(
			User user,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentCacheByIdRangeAsync(ids, user.Id, cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetPostCommentLikeCacheByIdRangeAsync(
			User user,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentLikeCacheByIdRangeAsync(ids, user.Id, cancellationToken);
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
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userPosts, userPostLikes, userPostComments, userPostCommentLikes, userPostsPostLikes, userPostsPostComments, userPostsPostCommentsPostCommentLikes, userPostCommentsPostCommentLikes, user.Id, cancellationToken);
		}
	}
}
