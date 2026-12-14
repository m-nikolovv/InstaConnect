namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

public record GetAllUserRolesQuery(
	UserRolesFilterQuery Filter,
	UserRolesSortingQuery Sorting,
	UserRolesPaginationQuery Pagination,
	CurrentUserQuery Current)
	: ISortableQuery<UserRolesSortingQuery, UserRolesSortTerm>, IPaginatableQuery<UserRolesPaginationQuery>, ICurrentUserableQuery;
