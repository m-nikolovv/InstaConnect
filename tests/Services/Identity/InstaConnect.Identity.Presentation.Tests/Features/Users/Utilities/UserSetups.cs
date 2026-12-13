using InstaConnect.Identity.Domain.Features.Users.Models.Responses;
using InstaConnect.Identity.Presentation.Features.Users.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public UserCommandController GetUserCommandController()
		{
			return serviceProvider.GetRequiredService<UserCommandController>();
		}

		public UserQueryController GetUserQueryController()
		{
			return serviceProvider.GetRequiredService<UserQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public UserCommandController GetUserCommandController()
		{
			return serviceScope.ServiceProvider.GetUserCommandController();
		}

		public UserQueryController GetUserQueryController()
		{
			return serviceScope.ServiceProvider.GetUserQueryController();
		}

		internal async Task<User?> GetByIdAsync(
		UserIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserId(id.Id),
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
		AddUserApiResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
		UpdateUserApiResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
		ActionResult<AddUserApiResponse> response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
		ActionResult<UpdateUserApiResponse> response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetUserByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetUserDetailsByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetCurrentUserByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.CurrentId), new UserId(request.CurrentId), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			GetCurrentUserDetailsByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.CurrentId), new UserId(request.CurrentId), cancellationToken);
		}
	}
}
