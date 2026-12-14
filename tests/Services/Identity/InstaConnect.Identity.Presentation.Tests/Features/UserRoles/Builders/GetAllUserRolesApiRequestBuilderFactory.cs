namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesApiRequestBuilderFactory
{
	public GetAllUserRolesApiRequestBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
