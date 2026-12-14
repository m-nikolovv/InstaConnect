namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

public class UserRoleIncludeDescriptorFactory : IUserRoleIncludeDescriptorFactory
{
	public IdentityIncludeDescriptor CreateUser()
	{
		return new(IdentityDestinationType.UserRole, IdentityIncludeType.User);
	}
}
