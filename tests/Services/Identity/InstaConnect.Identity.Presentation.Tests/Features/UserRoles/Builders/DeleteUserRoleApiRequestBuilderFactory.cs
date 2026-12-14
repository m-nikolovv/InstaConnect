namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;

public class DeleteUserRoleApiRequestBuilderFactory
{
	public DeleteUserRoleApiRequestBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
