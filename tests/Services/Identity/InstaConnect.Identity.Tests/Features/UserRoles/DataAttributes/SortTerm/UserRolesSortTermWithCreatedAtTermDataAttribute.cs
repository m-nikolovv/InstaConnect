namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortTerm;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesSortTermWithCreatedAtTermDataAttribute
	: SortEnumWithAscendingTermDataAttribute<UserRolesSortTerm, UserRole, DateTimeOffset>
{
	public UserRolesSortTermWithCreatedAtTermDataAttribute()
		: base(UserRolesSortTerm.ByCreatedAt, p => p.CreatedAtUtc)
	{
	}
}
