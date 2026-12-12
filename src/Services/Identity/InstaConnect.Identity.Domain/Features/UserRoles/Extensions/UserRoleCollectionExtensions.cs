namespace InstaConnect.Identity.Domain.Features.UserRoles.Extensions;

public static class UserRoleCollectionExtensions
{
	extension(ICollection<UserRole> userRoles)
	{
		public ICollection<UserRole> AddUser(User user)
		{
			foreach (var userRole in userRoles)
			{
				userRole.AddUser(user);
			}

			return userRoles;
		}
	}
}
