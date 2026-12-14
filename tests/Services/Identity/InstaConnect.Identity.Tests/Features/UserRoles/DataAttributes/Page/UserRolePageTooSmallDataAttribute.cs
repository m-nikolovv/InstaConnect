namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Page;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageTooSmallDataAttribute : TooSmallValueIntDataAttribute
{
	public UserRolePageTooSmallDataAttribute()
		: base(UserRoleConfigurations.PageMinValue)
	{
	}
}

