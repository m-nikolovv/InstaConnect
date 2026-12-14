namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;

public class AddUserRoleCommandRequestBuilderFactory
{
	public AddUserRoleCommandRequestBuilder Create(User user)
	{
		return new(user);
	}
}
