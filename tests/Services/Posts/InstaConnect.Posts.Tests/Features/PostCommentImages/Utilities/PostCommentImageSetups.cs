using InstaConnect.Posts.Domain.Features.PostCommentImages.Abstractions;
using InstaConnect.Posts.Infrastructure.Features.PostCommentImages.Abstractions;

namespace InstaConnect.Posts.Tests.Features.PostCommentImages.Utilities;

public static class PostCommentImageSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IPostCommentImageCommandRepository GetPostCommentImageCommandRepository()
		{
			return serviceProvider.GetRequiredService<IPostCommentImageCommandRepository>();
		}

		public IPostCommentImageCollection GetPostCommentImageCollection()
		{
			return serviceProvider.GetRequiredService<IPostCommentImageCollection>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IPostCommentImageCommandRepository GetPostCommentImageCommandRepository()
		{
			return serviceScope.ServiceProvider.GetPostCommentImageCommandRepository();
		}

		public async Task<PostCommentImage?> GetByIdAsync(
			PostCommentImageId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentImageCommandRepository().GetByIdAsync(id, cancellationToken);
		}

		public async Task<ICollection<PostCommentImage>> GetByIdRangeAsync(
			IEnumerable<PostCommentImageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetPostCommentImageCommandRepository().GetByIdRangeAsync(ids, cancellationToken);
		}

		public async Task AddAsync(
			PostCommentImage postCommentImage,
			CancellationToken cancellationToken)
		{
			var postCommentImageRepository = serviceScope.GetPostCommentImageCommandRepository();

			await postCommentImageRepository.AddAsync(postCommentImage, cancellationToken);
		}

		public async Task AddRangeAsync(
			IEnumerable<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			var postCommentImageRepository = serviceScope.GetPostCommentImageCommandRepository();

			await postCommentImageRepository.AddRangeAsync(postCommentImages, cancellationToken);
		}

		public async Task DeleteAsync(
			PostCommentImage postCommentImage,
			CancellationToken cancellationToken)
		{
			var commentCacheHandler = serviceScope.GetPostCommentCacheHandler();
			var postCommentImageRepository = serviceScope.GetPostCommentImageCommandRepository();

			await postCommentImageRepository.DeleteAsync(postCommentImage, cancellationToken);
			await commentCacheHandler.DeleteResponseAsync(postCommentImage.Id.Id, cancellationToken);
		}

		public async Task DeleteRangeAsync(
			IEnumerable<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			var commentCacheHandler = serviceScope.GetPostCommentCacheHandler();
			var postCommentImageRepository = serviceScope.GetPostCommentImageCommandRepository();

			await postCommentImageRepository.DeleteRangeAsync(postCommentImages, cancellationToken);
			await commentCacheHandler.DeleteResponseRangeAsync(postCommentImages.Select(p => p.Id.Id), cancellationToken);
		}

		public async Task SetupAddPostCommentImageAsync(
			User user,
			Post post,
			PostComment postComment,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(post, cancellationToken);
			await serviceScope.AddAsync(postComment, cancellationToken);
		}

		public async Task SetupAddPostCommentImageCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheAsync(postComment, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, currentUserId, cancellationToken);
		}

		public async Task SetupAddPostCommentImageCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddPostCommentImageCacheAsync(postComment, postCommentLikes, currentUserId.Id, cancellationToken);
		}

		public async Task SetupDeletePostCommentImageAsync(
			User user,
			Post post,
			PostComment postComment,
			PostCommentImage postCommentImage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(post, cancellationToken);
			await serviceScope.AddAsync(postComment, cancellationToken);
			await serviceScope.AddAsync(postCommentImage, cancellationToken);
		}

		public async Task SetupDeletePostCommentImageCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddPostCommentCacheAsync(postComment, currentUserId, cancellationToken);
			await serviceScope.AddPostCommentLikeCacheRangeAsync(postCommentLikes, currentUserId, cancellationToken);
		}

		public async Task SetupDeletePostCommentImageCacheAsync(
			PostComment postComment,
			ICollection<PostCommentLike> postCommentLikes,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeletePostCommentImageCacheAsync(postComment, postCommentLikes, currentUserId.Id, cancellationToken);
		}

		public async Task SetupGetAllPostCommentImagesAsync(
			ICollection<User> users,
			ICollection<Post> posts,
			ICollection<PostComment> postComments,
			ICollection<PostCommentImage> postCommentImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddRangeAsync(users, cancellationToken);
			await serviceScope.AddRangeAsync(posts, cancellationToken);
			await serviceScope.AddRangeAsync(postComments, cancellationToken);
			await serviceScope.AddRangeAsync(postCommentImages, cancellationToken);
		}

		public async Task SetupGetPostCommentImageByIdAsync(
			User user,
			Post post,
			PostComment postComment,
			PostCommentImage postCommentImage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(post, cancellationToken);
			await serviceScope.AddAsync(postComment, cancellationToken);
			await serviceScope.AddAsync(postCommentImage, cancellationToken);
		}
	}
}
