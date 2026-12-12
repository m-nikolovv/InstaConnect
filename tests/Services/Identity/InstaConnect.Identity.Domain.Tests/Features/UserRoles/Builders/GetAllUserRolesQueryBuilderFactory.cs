namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesQueryBuilderFactory
{
	public GetAllUserRolesQueryBuilder Create(UserRole userRole, UserId currentUserId)
	{
		return new(userRole, currentUserId);
	}
}
