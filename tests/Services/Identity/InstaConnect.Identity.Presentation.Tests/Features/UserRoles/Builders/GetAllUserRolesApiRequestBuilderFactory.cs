namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesApiRequestBuilderFactory
{
	public GetAllUserRolesApiRequestBuilder Create(UserRole userRole, UserId currentId)
	{
		return new(userRole, currentId);
	}
}
