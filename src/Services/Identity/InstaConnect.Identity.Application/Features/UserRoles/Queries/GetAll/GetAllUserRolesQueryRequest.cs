namespace InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;

public record GetAllUserRolesQueryRequest(
	string Id,
	string CurrentId,
	CommonSortOrder SortOrder,
	UserRolesSortTerm SortTerm,
	int Page,
	int PageSize)
	: IQueryRequest<GetAllUserRolesQueryResponse>, ISortableQueryRequest<UserRolesSortTerm>, IPaginatableQueryRequest, ICurrentUserableQueryRequest;
