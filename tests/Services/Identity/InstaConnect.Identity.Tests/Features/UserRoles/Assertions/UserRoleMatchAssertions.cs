using InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

public static class UserRoleMatchAssertions
{
	extension(UserRole u)
	{
		public void ShouldSatisfy(UserRole userRole)
		{
			u.ShouldSatisfy(u => u.Matches(userRole));
		}
	}
}
