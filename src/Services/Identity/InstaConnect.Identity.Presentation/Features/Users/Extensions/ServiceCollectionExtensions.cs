using InstaConnect.Identity.Presentation.Features.Users.Models.Options;

namespace InstaConnect.Identity.Presentation.Features.Users.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserServices()
		{
			serviceCollection.AddValidatedOptions<UserOptions>(UserOptions.SectionName);

			return serviceCollection;
		}
	}
}
