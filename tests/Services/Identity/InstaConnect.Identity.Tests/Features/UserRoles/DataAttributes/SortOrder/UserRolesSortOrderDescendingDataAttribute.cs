namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortOrder;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesSortOrderDescendingDataAttribute : SortEnumDataAttribute<CommonSortOrder>
{
	public UserRolesSortOrderDescendingDataAttribute()
		: base(CommonSortOrder.Descending)
	{
	}
}
