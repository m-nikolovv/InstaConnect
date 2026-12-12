using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requirements;
using InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserRoleServices()
		{
			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(UserRoleAuthorizationPolicies.Add, new UserRoleAddRequirement([Role.Admin]))
				.AddRequirementPolicy(UserRoleAuthorizationPolicies.Delete, new UserRoleDeleteRequirement([Role.Admin]))
				.AddRequirementPolicy(UserRoleAuthorizationPolicies.GetAll, new UserRoleGetAllRequirement([Role.Admin]));

			return serviceCollection;
		}
	}
}
