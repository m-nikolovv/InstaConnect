using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

public static class UserRoleRouteFactory
{
	public static string GetDefault(string id)
	{
		const string Format = "api/v1/users/{0}/roles";

		return Format.FormatCurrentCulture(id);
	}

	public static string GetId(string id, Role role)
	{
		const string Format = "{0}/{1}";

		return Format.FormatCurrentCulture(
			GetDefault(id),
			role);
	}

	public static string GetRoute(GetAllUserRolesApiRequest request)
	{
		const string Format = "{0}?sortOrder={1}&sortTerm={2}&page={3}&pageSize={4}";

		return Format.FormatCurrentCulture(
			GetDefault(request.Id),
			request.SortOrder,
			request.SortTerm,
			request.Page,
			request.PageSize);
	}

	public static string GetRoute(AddUserRoleApiRequest request)
	{
		return GetDefault(request.Id);
	}

	public static string GetRoute(DeleteUserRoleApiRequest request)
	{
		return GetId(request.Id, request.Role);
	}
}
