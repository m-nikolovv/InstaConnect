namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortOrder;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesSortOrderAscendingDataAttribute : SortEnumDataAttribute<CommonSortOrder>
{
	public UserRolesSortOrderAscendingDataAttribute()
		: base(CommonSortOrder.Ascending)
	{
	}
}
