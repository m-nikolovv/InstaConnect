namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.PageSize;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageSizeTooLargeWithMessageDataAttribute : TooLargeIntWithMessageDataAttribute
{
	public UserRolePageSizeTooLargeWithMessageDataAttribute()
		: base(UserRoleConfigurations.PageSizeMaxValue)
	{
	}
}
