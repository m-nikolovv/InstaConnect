using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Controllers.v1;

namespace InstaConnect.Posts.Presentation.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public PostCommentLikeCommandController GetPostCommentLikeCommandController()
		{
			return serviceProvider.GetRequiredService<PostCommentLikeCommandController>();
		}

		public PostCommentLikeQueryController GetPostCommentLikeQueryController()
		{
			return serviceProvider.GetRequiredService<PostCommentLikeQueryController>();
		}

		public UserPostCommentLikeQueryController GetUserPostCommentLikeQueryController()
		{
			return serviceProvider.GetRequiredService<UserPostCommentLikeQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public PostCommentLikeCommandController GetPostCommentLikeCommandController()
		{
			return serviceScope.ServiceProvider.GetPostCommentLikeCommandController();
		}

		public PostCommentLikeQueryController GetPostCommentLikeQueryController()
		{
			return serviceScope.ServiceProvider.GetPostCommentLikeQueryController();
		}

		public UserPostCommentLikeQueryController GetUserPostCommentLikeQueryController()
		{
			return serviceScope.ServiceProvider.GetUserPostCommentLikeQueryController();
		}

		internal async Task<PostCommentLike?> GetByIdAsync(
		PostCommentLikeIdApiResponse id,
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
			AddPostCommentLikeApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostCommentLike?> GetByIdAsync(
			ActionResult<AddPostCommentLikeApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<PostCommentLikeResponse?> GetCacheByIdAsync(
			GetPostCommentLikeByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentLikeId(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.UserId)), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
