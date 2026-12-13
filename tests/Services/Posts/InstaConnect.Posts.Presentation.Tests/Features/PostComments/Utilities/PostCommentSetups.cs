using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostComments.Controllers.v1;

namespace InstaConnect.Posts.Presentation.Tests.Features.PostComments.Utilities;

public static class PostCommentSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public PostCommentCommandController GetPostCommentCommandController()
		{
			return serviceProvider.GetRequiredService<PostCommentCommandController>();
		}

		public PostCommentQueryController GetPostCommentQueryController()
		{
			return serviceProvider.GetRequiredService<PostCommentQueryController>();
		}

		public UserPostCommentQueryController GetUserPostCommentQueryController()
		{
			return serviceProvider.GetRequiredService<UserPostCommentQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public PostCommentCommandController GetPostCommentCommandController()
		{
			return serviceScope.ServiceProvider.GetPostCommentCommandController();
		}

		public PostCommentQueryController GetPostCommentQueryController()
		{
			return serviceScope.ServiceProvider.GetPostCommentQueryController();
		}

		public UserPostCommentQueryController GetUserPostCommentQueryController()
		{
			return serviceScope.ServiceProvider.GetUserPostCommentQueryController();
		}

		internal async Task<PostComment?> GetByIdAsync(
		PostCommentIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new PostCommentId(
							   new(id.Id),
							   id.CommentId),
				cancellationToken);
		}

		public async Task<PostComment?> GetByIdAsync(
			AddPostCommentApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostComment?> GetByIdAsync(
			UpdatePostCommentApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostComment?> GetByIdAsync(
			ActionResult<AddPostCommentApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<PostComment?> GetByIdAsync(
			ActionResult<UpdatePostCommentApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<PostCommentResponse?> GetCacheByIdAsync(
			GetPostCommentByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
