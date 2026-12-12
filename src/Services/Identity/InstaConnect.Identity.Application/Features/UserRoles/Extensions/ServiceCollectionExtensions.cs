namespace InstaConnect.Identity.Application.Features.UserRoles.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserRoleServices()
		{
			return serviceCollection;
		}
	}
}
