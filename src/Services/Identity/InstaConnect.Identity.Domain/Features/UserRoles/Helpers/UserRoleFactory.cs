namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

internal class UserRoleFactory : IUserRoleFactory
{
	private readonly IDateTimeProvider _dateTimeProvider;

	public UserRoleFactory(IDateTimeProvider dateTimeProvider)
	{
		_dateTimeProvider = dateTimeProvider;
	}

	public UserRole Create(UserId id, Role role)
	{
		var utcNow = _dateTimeProvider.GetOffsetUtcNow();
		var userRole = new UserRole(
			new(id, role),
			utcNow);

		return userRole;
	}
}
