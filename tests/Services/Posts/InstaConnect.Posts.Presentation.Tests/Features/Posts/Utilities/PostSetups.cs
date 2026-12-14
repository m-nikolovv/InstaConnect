using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using InstaConnect.Posts.Presentation.Features.Posts.Controllers.v1;

namespace InstaConnect.Posts.Presentation.Tests.Features.Posts.Utilities;

public static class PostSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public PostCommandController GetPostCommandController()
		{
			return serviceProvider.GetRequiredService<PostCommandController>();
		}

		public PostQueryController GetPostQueryController()
		{
			return serviceProvider.GetRequiredService<PostQueryController>();
		}

		public UserPostQueryController GetUserPostQueryController()
		{
			return serviceProvider.GetRequiredService<UserPostQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public PostCommandController GetPostCommandController()
		{
			return serviceScope.ServiceProvider.GetPostCommandController();
		}

		public PostQueryController GetPostQueryController()
		{
			return serviceScope.ServiceProvider.GetPostQueryController();
		}

		public UserPostQueryController GetUserPostQueryController()
		{
			return serviceScope.ServiceProvider.GetUserPostQueryController();
		}

		internal async Task<Post?> GetByIdAsync(
		PostIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new PostId(id.Id),
				cancellationToken);
		}

		public async Task<Post?> GetByIdAsync(
			AddPostApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<Post?> GetByIdAsync(
			UpdatePostApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<Post?> GetByIdAsync(
			ActionResult<AddPostApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<Post?> GetByIdAsync(
			ActionResult<UpdatePostApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<PostResponse?> GetCacheByIdAsync(
			GetPostByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostId(request.Id), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
