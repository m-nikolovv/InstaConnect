namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortTerm;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesSortTermCreatedAtDataAttribute
	: SortEnumDataAttribute<UserRolesSortTerm>
{
	public UserRolesSortTermCreatedAtDataAttribute()
		: base(UserRolesSortTerm.ByCreatedAt)
	{
	}
}
