namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleGenerator
{
	extension(UserRole baseUserRole)
	{
		public ICollection<UserRole> GenerateAttached(IEnumerable<User> users)
		{
			var userRoles = baseUserRole.Generate(users);

			foreach (var userRole in userRoles.Where(u => u != baseUserRole))
			{
				userRole.User!.AddUserRole(userRole);
			}

			return userRoles;
		}

		public ICollection<UserRole> Generate(IEnumerable<User> users)
		{
			return [.. users
			   .Select(user =>
					   {
						   var userRole = new UserRole(
							   new(user.Id, UserRoleDataFaker.GetRole()),
							   UserRoleDataFaker.GetCreatedAtUtc());

						   if (baseUserRole.Id == userRole.Id)
						   {
							   return baseUserRole;
						   }

						   userRole.AddUser(user);

						   return userRole;
					   })];
		}
	}
}
