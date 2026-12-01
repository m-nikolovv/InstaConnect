using InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserClaimServices()
		{
			serviceCollection.AddValidatedOptions<UserClaimOptions>(UserClaimOptions.SectionName);

			return serviceCollection;
		}
	}
}
