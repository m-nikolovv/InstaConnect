namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesQueryRequestBuilderFactory
{
	public GetAllUserRolesQueryRequestBuilder Create(UserRole userRole, UserId currentId)
	{
		return new(userRole, currentId);
	}
}
