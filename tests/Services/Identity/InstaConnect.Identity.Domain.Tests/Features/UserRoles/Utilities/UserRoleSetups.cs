
namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;

public static class UserRoleDomainSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserRoleCommandService GetRoleCommandService()
		{
			return serviceProvider.GetRequiredService<IUserRoleCommandService>();
		}

		public IUserRoleQueryService GetRoleQueryService()
		{
			return serviceProvider.GetRequiredService<IUserRoleQueryService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserRoleCommandService GetRoleCommandService()
		{
			return serviceScope.ServiceProvider.GetRoleCommandService();
		}

		public IUserRoleQueryService GetRoleQueryService()
		{
			return serviceScope.ServiceProvider.GetRoleQueryService();
		}
	}
}
