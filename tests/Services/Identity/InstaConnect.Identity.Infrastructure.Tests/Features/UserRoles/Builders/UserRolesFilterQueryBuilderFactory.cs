namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Builders;

public class UserRolesFilterQueryBuilderFactory
{
	public UserRolesFilterQueryBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
