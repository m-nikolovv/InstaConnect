namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Page;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageTooLargeDataAttribute : TooLargeIntDataAttribute
{
	public UserRolePageTooLargeDataAttribute()
		: base(UserRoleConfigurations.PageMaxValue)
	{
	}
}

