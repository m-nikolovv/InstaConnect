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
			serviceCollection.AddValidatedOptions<PostOptions>(PostOptions.SectionName);

			serviceCollection
				.AddAuthorizationHandler<PostRolesAuthorizationHandler>()
				.AddAuthorizationHandler<PostOwnerAuthorizationHandler>();

			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(PostAuthorizationPolicies.Update, new PostOwnerRequirement(nameof(UpdatePostApiRequest.Id)))
				.AddRequirementPolicy(PostAuthorizationPolicies.Delete, new PostRolesRequirement([ApplicationClaims.Admin]), new PostOwnerRequirement(nameof(DeletePostApiRequest.Id)));

			return serviceCollection;
		}
	}
}
