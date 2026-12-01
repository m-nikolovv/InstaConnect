using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostImages.Models.Entities;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostLikes.Controllers.v1;

namespace InstaConnect.Posts.Presentation.Tests.Features.PostLikes.Utilities;

public static class PostLikeSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public PostLikeCommandController GetPostLikeCommandController()
		{
			return serviceProvider.GetRequiredService<PostLikeCommandController>();
		}

		public PostLikeQueryController GetPostLikeQueryController()
		{
			return serviceProvider.GetRequiredService<PostLikeQueryController>();
		}

		public UserPostLikeQueryController GetUserPostLikeQueryController()
		{
			return serviceProvider.GetRequiredService<UserPostLikeQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public PostLikeCommandController GetPostLikeCommandController()
		{
			return serviceScope.ServiceProvider.GetPostLikeCommandController();
		}

		public PostLikeQueryController GetPostLikeQueryController()
		{
			return serviceScope.ServiceProvider.GetPostLikeQueryController();
		}

		public UserPostLikeQueryController GetUserPostLikeQueryController()
		{
			return serviceScope.ServiceProvider.GetUserPostLikeQueryController();
		}

		internal async Task<PostLike?> GetByIdAsync(
		PostLikeIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new PostLikeId(
							   new(id.Id),
							   new(id.UserId)),
				cancellationToken);
		}

		public async Task<PostLike?> GetByIdAsync(
			AddPostLikeApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostLike?> GetByIdAsync(
			ActionResult<AddPostLikeApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<PostLikeResponse?> GetCacheByIdAsync(
			DeletePostLikeApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostLikeId(new PostId(request.Id), new UserId(request.UserId)), new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostLikeResponse?> GetCacheByIdAsync(
			GetPostLikeByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostLikeId(new PostId(request.Id), new UserId(request.UserId)), new UserId(request.CurrentUserId), cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			AddPostLikeApiRequest request,
			PostId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.UserId), cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			DeletePostLikeApiRequest request,
			PostId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.UserId), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddPostLikeApiRequest request,
			User user,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostLikeAsync(user, post, cancellationToken);
		}

		public async Task SetupAddCacheAsync(
			AddPostLikeApiRequest request,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostLikeCacheAsync(post, postLikes, postComments, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCacheAsync(
			AddPostLikeApiRequest request,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheAsync(post, request.UserId, cancellationToken);
		}

		public async Task AddPostCacheAsync(
			DeletePostLikeApiRequest request,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheAsync(post, request.UserId, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeletePostLikeApiRequest request,
			User user,
			Post post,
			PostLike postLike,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostLikeAsync(user, post, postLike, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeletePostLikeApiRequest request,
			Post post,
			PostLike postLike,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostLikeCacheAsync(post, postLike, postLikes, postComments, postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostLikeCacheAsync(
			DeletePostLikeApiRequest request,
			PostLike postLike,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheAsync(postLike, request.UserId, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllPostLikesApiRequest request,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostLikesAsync(users, posts, postLikes, postImages, postComments, cancellationToken);
		}

		public async Task SetupGetAllForUserAsync(
			GetAllPostLikesForUserApiRequest request,
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllPostLikesForUserAsync(users, posts, postLikes, postImages, postComments, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetPostLikeByIdApiRequest request,
			ICollection<User> users,
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostImage> postImages,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetPostLikeByIdAsync(users, post, postLikes, postImages, postComments, cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			AddPostLikeApiRequest request,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostLikeApiRequest request,
			IEnumerable<PostLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			AddPostLikeApiRequest request,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentResponse>> GetCacheByIdRangeAsync(
			DeletePostLikeApiRequest request,
			IEnumerable<PostCommentId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			AddPostLikeApiRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task<ICollection<PostCommentLikeResponse>> GetCacheByIdRangeAsync(
			DeletePostLikeApiRequest request,
			IEnumerable<PostCommentLikeId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.UserId), cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			AddPostLikeApiRequest request,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostLikeCacheRangeAsync(
			DeletePostLikeApiRequest request,
			ICollection<PostLike> postLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			AddPostLikeApiRequest request,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentCacheRangeAsync(
			DeletePostLikeApiRequest request,
			ICollection<PostComment> postComments,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			AddPostLikeApiRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.UserId, cancellationToken);
		}

		public async Task AddPostCommentLikeCacheRangeAsync(
			DeletePostLikeApiRequest request,
			ICollection<PostCommentLike> postCommentLikes,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, request.UserId, cancellationToken);
		}
	}
}
