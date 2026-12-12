namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.PageSize;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageSizeTooLargeDataAttribute : TooLargeIntDataAttribute
{
	public UserRolePageSizeTooLargeDataAttribute()
		: base(UserRoleConfigurations.PageSizeMaxValue)
	{
	}
}

