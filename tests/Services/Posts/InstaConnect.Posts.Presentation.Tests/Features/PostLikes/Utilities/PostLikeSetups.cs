using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.ValueObjects;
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
			GetPostLikeByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostLikeId(new PostId(request.Id), new UserId(request.UserId)), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
