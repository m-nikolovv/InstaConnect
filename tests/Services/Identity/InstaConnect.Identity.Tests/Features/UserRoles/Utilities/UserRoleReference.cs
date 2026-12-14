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

		public UserRole FirstNot(UserRole userRole)
		{
			return userRoles.First(u => u.Id != userRole.Id);
		}

		public UserRole FirstByNotUser(User user)
		{
			return userRoles.First(u => u.Id.Id != user.Id);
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
