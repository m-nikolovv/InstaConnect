using InstaConnect.Posts.Domain.Features.PostImages.Abstractions;
using InstaConnect.Posts.Infrastructure.Features.PostImages.Abstractions;

namespace InstaConnect.Posts.Tests.Features.PostImages.Utilities;

public static class PostImageSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IPostImageCommandRepository GetPostImageCommandRepository()
		{
			return serviceProvider.GetRequiredService<IPostImageCommandRepository>();
		}

		public IPostImageCollection GetPostImageCollection()
		{
			return serviceProvider.GetRequiredService<IPostImageCollection>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IPostImageCommandRepository GetPostImageCommandRepository()
		{
			return serviceScope.ServiceProvider.GetPostImageCommandRepository();
		}

		public async Task<PostImage?> GetByIdAsync(
			PostImageId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostImageCommandRepository().GetByIdAsync(id, cancellationToken);
		}

		public async Task<ICollection<PostImage>> GetByIdRangeAsync(
			IEnumerable<PostImageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostImageCommandRepository().GetByIdRangeAsync(ids, cancellationToken);
		}

		public async Task AddAsync(
			PostImage postImage,
			CancellationToken cancellationToken)
		{
			var postImageRepository = serviceScope.GetPostImageCommandRepository();

			await postImageRepository.AddAsync(postImage, cancellationToken);
		}

		public async Task AddRangeAsync(
			IEnumerable<PostImage> postImages,
			CancellationToken cancellationToken)
		{
			var postImageRepository = serviceScope.GetPostImageCommandRepository();

			await postImageRepository.AddRangeAsync(postImages, cancellationToken);
		}

		public async Task DeleteAsync(
			PostImage postImage,
			CancellationToken cancellationToken)
		{
			var cacheHandler = serviceScope.GetPostCacheHandler();
			var postImageRepository = serviceScope.GetPostImageCommandRepository();

			await postImageRepository.DeleteAsync(postImage, cancellationToken);
			await cacheHandler.DeleteResponseAsync(postImage.Id.Id, cancellationToken);
		}

		public async Task DeleteRangeAsync(
			IEnumerable<PostImage> postImages,
			CancellationToken cancellationToken)
		{
			var cacheHandler = serviceScope.GetPostCacheHandler();
			var postImageRepository = serviceScope.GetPostImageCommandRepository();

			await postImageRepository.DeleteRangeAsync(postImages, cancellationToken);
			await cacheHandler.DeleteResponseRangeAsync(postImages.Select(p => p.Id.Id), cancellationToken);
		}

		public async Task SetupAddPostImageAsync(
			User user,
			Post post,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(post, cancellationToken);
		}

		public async Task SetupAddPostImageCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheAsync(post, currentUserId, cancellationToken);
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, currentUserId, cancellationToken);
		}

		public async Task SetupAddPostImageCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostImageCacheAsync(post, postLikes, postComments, postCommentLikes, currentUserId.Id, cancellationToken);
		}

		public async Task SetupDeletePostImageAsync(
			User user,
			Post post,
			PostImage postImage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(post, cancellationToken);
			await serviceScope.AddAsync(postImage, cancellationToken);
		}

		public async Task SetupDeletePostImageCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCacheAsync(post, currentUserId, cancellationToken);
			await serviceScope.AddPostLikeCacheRangeAsync(postLikes, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentCacheRangeAsync(postComments, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, currentUserId, cancellationToken);
		}

		public async Task SetupDeletePostImageCacheAsync(
			Post post,
			ICollection<PostLike> postLikes,
			ICollection<PostComment> postComments,
			ICollection<PostCommentLike> postCommentLikes,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostImageCacheAsync(post, postLikes, postComments, postCommentLikes, currentUserId.Id, cancellationToken);
		}

		public async Task SetupGetAllPostImagesAsync(
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostImage> postImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddRangeAsync(users, cancellationToken);
			await serviceScope.AddRangeAsync(posts, cancellationToken);
			await serviceScope.AddRangeAsync(postImages, cancellationToken);
		}

		public async Task SetupGetPostImageByIdAsync(
			User user,
			Post post,
			PostImage postImage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(post, cancellationToken);
			await serviceScope.AddAsync(postImage, cancellationToken);
		}
	}
}
