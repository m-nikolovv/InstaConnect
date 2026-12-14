using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Identity.Presentation.Features.Users.Models.Requirements;
using InstaConnect.Identity.Presentation.Features.Users.Utilities;

namespace InstaConnect.Identity.Presentation.Features.Users.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserServices()
		{
			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(UserAuthorizationPolicies.Delete, new UserDeleteRequirement([Role.Admin]))
				.AddRequirementPolicy(UserAuthorizationPolicies.GetDetailsById, new UserGetDetailsByIdRequirement([Role.Admin]));

			return serviceCollection;
		}
	}
}
