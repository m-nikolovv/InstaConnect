namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleReference
{
	extension(ICollection<UserRole> userRoles)
	{
		public ICollection<UserRole> SetUser()
		{
			foreach (var userRole in userRoles)
			{
				userRole.SetUser();
			}

			return userRoles;
		}
	}

	extension(UserRole? userRole)
	{
		public UserRole? SetUser()
		{
			userRole?.User?.AddUserRole(userRole);

			return userRole;
		}
	}
}
