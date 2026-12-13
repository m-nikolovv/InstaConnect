namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesQueryBuilderFactory
{
	public GetAllUserRolesQueryBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
