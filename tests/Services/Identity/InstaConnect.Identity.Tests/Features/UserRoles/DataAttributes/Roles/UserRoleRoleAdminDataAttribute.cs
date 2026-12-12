namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRoleRoleAdminDataAttribute
	: SortEnumDataAttribute<Role>
{
	public UserRoleRoleAdminDataAttribute()
		: base(Role.Admin)
	{
	}
}
