namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;

public class DeleteUserRoleCommandRequestBuilderFactory
{
	public DeleteUserRoleCommandRequestBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
