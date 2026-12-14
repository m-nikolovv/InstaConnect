namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.SortTermers;

internal class ByCreatedAtSortTerner : IUserRolesSortTermer
{
	public UserRolesSortTerm SortTerm => UserRolesSortTerm.ByCreatedAt;

	public Expression<Func<UserRoleResponse, object>> Term => p => p.CreatedAtUtc;
}
