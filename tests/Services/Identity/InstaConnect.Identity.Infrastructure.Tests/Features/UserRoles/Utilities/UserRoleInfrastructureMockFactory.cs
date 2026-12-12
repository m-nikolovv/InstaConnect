using InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

public static class UserRoleInfrastructureMockFactory
{
	public static IUserRoleCollection CreateCollection()
	{
		return Mocker.Mock<IUserRoleCollection>();
	}

	public static IUserRoleFluent CreateFluent()
	{
		return Mocker.Mock<IUserRoleFluent>();
	}

	public static IUserRoleResponseFluent CreateResponseFluent()
	{
		return Mocker.Mock<IUserRoleResponseFluent>();
	}

	public static IUserRoleCacheHandler CreateCacheHandler()
	{
		return Mocker.Mock<IUserRoleCacheHandler>();
	}
}
