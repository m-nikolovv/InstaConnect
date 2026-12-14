namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleIncludeDescriptorFactory
{
	public IdentityIncludeDescriptor CreateUser();
}
