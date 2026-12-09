using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Posts.Presentation.Features.Posts.Helpers.Authorizations;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Options;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Requests;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;
using InstaConnect.Posts.Presentation.Features.Posts.Utilities;

namespace InstaConnect.Posts.Presentation.Features.Posts.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostServices()
		{
			serviceCollection.AddValidatedOptions<PostHubOptions>(PostHubOptions.SectionName);

			serviceCollection.AddAuthorizationHandler<PostOwnerAuthorizationHandler>();

			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(PostAuthorizationPolicies.Update, new PostUpdateRequirement(nameof(UpdatePostApiRequest.Id)))
				.AddRequirementPolicy(PostAuthorizationPolicies.Delete, new PostDeleteRequirement(nameof(DeletePostApiRequest.Id), [ApplicationClaims.Admin]));

			return serviceCollection;
		}
	}
}
