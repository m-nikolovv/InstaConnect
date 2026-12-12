namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

public record UserRolesSortingQuery(
	CommonSortOrder Order,
	UserRolesSortTerm Term) : ISortingQuery<UserRolesSortTerm>;
