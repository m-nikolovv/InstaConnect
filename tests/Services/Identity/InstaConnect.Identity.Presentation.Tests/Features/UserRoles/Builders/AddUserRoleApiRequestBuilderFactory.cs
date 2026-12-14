namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;

public class AddUserRoleApiRequestBuilderFactory
{
	public AddUserRoleApiRequestBuilder Create(User user)
	{
		return new(user);
	}
}
