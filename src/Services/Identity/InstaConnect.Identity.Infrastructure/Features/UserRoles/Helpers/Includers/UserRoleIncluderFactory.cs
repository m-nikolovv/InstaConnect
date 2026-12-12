namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Includers;

internal class UserRoleIncluderFactory
	: IncluderFactory<IdentityIncludeType, IdentityDestinationType, IdentityIncludeDescriptor, IUserRoleIncluder, UserRole>, IUserRoleIncluderFactory
{
	public UserRoleIncluderFactory(IEnumerable<IUserRoleIncluder> includers) : base(includers)
	{
	}
}
