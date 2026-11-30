using InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.Posts.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostServices()
		{
			serviceCollection.AddValidatedOptions<PostOptions>(PostOptions.SectionName);

			return serviceCollection;
		}
	}
}
