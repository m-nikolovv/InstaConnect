namespace InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

public static class UserRoleRoutes
{
	public const string Resource = "api/v{version:apiVersion}/users/{id}/roles";

	public const string Id = "{role}";

	public const string Hub = "/hubs/user-roles";

	public const string Version1 = "1.0";
}
