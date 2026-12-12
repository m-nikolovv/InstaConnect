using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;
using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

public static class UserRoleSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public UserRoleCommandController GetUserRoleCommandController()
		{
			return serviceProvider.GetRequiredService<UserRoleCommandController>();
		}

		public UserRoleQueryController GetUserRoleQueryController()
		{
			return serviceProvider.GetRequiredService<UserRoleQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public UserRoleCommandController GetUserRoleCommandController()
		{
			return serviceScope.ServiceProvider.GetUserRoleCommandController();
		}

		public UserRoleQueryController GetUserRoleQueryController()
		{
			return serviceScope.ServiceProvider.GetUserRoleQueryController();
		}

		internal async Task<UserRole?> GetByIdAsync(
		UserRoleIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserRoleId(new(id.Id), id.Role),
				cancellationToken);
		}

		public async Task<UserRole?> GetByIdAsync(
		AddUserRoleApiResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<UserRole?> GetByIdAsync(
		ActionResult<AddUserRoleApiResponse> response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}
	}
}
