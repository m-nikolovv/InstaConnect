using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostLikeServices()
		{
			serviceCollection.AddValidatedOptions<PostLikeHubOptions>(PostLikeHubOptions.SectionName);

			return serviceCollection;
		}
	}
}
