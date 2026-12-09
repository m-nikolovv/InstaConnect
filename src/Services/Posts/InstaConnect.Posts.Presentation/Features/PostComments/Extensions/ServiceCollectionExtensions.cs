using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Posts.Presentation.Features.PostComments.Helpers.Authorizations;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Requests;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Requirements;
using InstaConnect.Posts.Presentation.Features.PostComments.Utilities;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostCommentServices()
		{
			serviceCollection.AddValidatedOptions<PostCommentHubOptions>(PostCommentHubOptions.SectionName);

			serviceCollection.AddAuthorizationHandler<PostCommentOwnerAuthorizationHandler>();

			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(PostCommentAuthorizationPolicies.Update, new PostCommentUpdateRequirement(nameof(UpdatePostCommentApiRequest.Id), nameof(UpdatePostCommentApiRequest.CommentId)))
				.AddRequirementPolicy(PostCommentAuthorizationPolicies.Delete, new PostCommentDeleteRequirement(nameof(DeletePostCommentApiRequest.Id), nameof(DeletePostCommentApiRequest.CommentId), [ApplicationClaims.Admin]));

			return serviceCollection;
		}
	}
}
