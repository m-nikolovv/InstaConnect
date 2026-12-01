using InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostCommentServices()
		{
			serviceCollection.AddValidatedOptions<PostCommentOptions>(PostCommentOptions.SectionName);

			return serviceCollection;
		}
	}
}
