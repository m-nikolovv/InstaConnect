namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.PageSize;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageSizeTooSmallWithMessageDataAttribute : TooSmallIntWithMessageDataAttribute
{
	public UserRolePageSizeTooSmallWithMessageDataAttribute()
		: base(UserRoleConfigurations.PageSizeMinValue)
	{
	}
}
