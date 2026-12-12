namespace InstaConnect.Identity.Domain.Features.UserRoles.Utilities;

public static class UserRoleExceptionErrorMessages
{
	public static string GetNotFoundMessage(UserRoleId id)
	{
		const string Format = "UserRole(id: {0}, role: {1}) does not exist";

		return Format.FormatCurrentCulture(id.Id.Id, id.Role);
	}

	public static string GetAlreadyExistsMessage(UserRoleId id)
	{
		const string Format = "UserRole(id: {0}, role: {1}) already exists";

		return Format.FormatCurrentCulture(id.Id.Id, id.Role);
	}

	public static string GetSortTermNotSupportedMessage(UserRolesSortTerm sortTerm)
	{
		const string Format = "UserRoleSortTerm(type: {0}) is not supported";

		return Format.FormatCurrentCulture(sortTerm);
	}
}
