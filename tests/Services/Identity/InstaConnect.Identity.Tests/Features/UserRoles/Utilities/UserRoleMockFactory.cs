using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleMockFactory
{
	public static IUserRoleIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserRoleIncludeBuilderFactory(new UserRoleIncludeDescriptorFactory());
	}
}
