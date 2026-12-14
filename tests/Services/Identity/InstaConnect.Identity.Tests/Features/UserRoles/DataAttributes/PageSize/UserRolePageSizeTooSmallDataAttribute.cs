namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.PageSize;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageSizeTooSmallDataAttribute : TooSmallValueIntDataAttribute
{
	public UserRolePageSizeTooSmallDataAttribute()
		: base(UserRoleConfigurations.PageSizeMinValue)
	{
	}
}

