namespace InstaConnect.Identity.Tests.Features.UserRoles.Builders;

public class UserRoleIdBuilderFactory
{
	public UserRoleIdBuilder Create(UserRoleId id)
	{
		return new(id);
	}
}
