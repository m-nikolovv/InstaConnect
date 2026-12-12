using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

public static class UserRoleDefaultValues
{
	public const Role Role = Role.None;

	public const UserRolesSortTerm SortTerm = UserRolesSortTerm.ByCreatedAt;

	public const int Page = 1;

	public const int PageSize = 20;
}
