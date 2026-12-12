namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Page;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageTooSmallWithMessageDataAttribute : TooSmallIntWithMessageDataAttribute
{
	public UserRolePageTooSmallWithMessageDataAttribute()
		: base(UserRoleConfigurations.PageMinValue)
	{
	}
}

