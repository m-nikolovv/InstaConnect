namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Page;


[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolePageTooLargeWithMessageDataAttribute : TooLargeIntWithMessageDataAttribute
{
	public UserRolePageTooLargeWithMessageDataAttribute()
		: base(UserRoleConfigurations.PageMaxValue)
	{
	}
}

