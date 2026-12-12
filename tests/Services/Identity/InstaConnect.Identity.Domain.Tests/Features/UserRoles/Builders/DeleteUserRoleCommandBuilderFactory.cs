namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class DeleteUserRoleCommandBuilderFactory
{
	public DeleteUserRoleCommandBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
