using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostCommentLikeServices()
		{
			serviceCollection.AddValidatedOptions<PostCommentLikeHubOptions>(PostCommentLikeHubOptions.SectionName);

			return serviceCollection;
		}
	}
}
