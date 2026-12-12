namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class AddUserRoleCommandBuilderFactory
{
	public AddUserRoleCommandBuilder Create(User user)
	{
		return new(user);
	}
}
