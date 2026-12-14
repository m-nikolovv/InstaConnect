namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

public record UserRolesPaginationQuery(
	int Page,
	int PageSize) : IPaginationQuery;
