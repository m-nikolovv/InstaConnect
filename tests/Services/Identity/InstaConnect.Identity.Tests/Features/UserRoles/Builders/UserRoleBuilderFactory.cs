namespace InstaConnect.Identity.Tests.Features.UserRoles.Builders;

public class UserRoleBuilderFactory
{
	public UserRoleBuilder Create(User user)
	{
		return new(user);
	}

	public UserRoleBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
