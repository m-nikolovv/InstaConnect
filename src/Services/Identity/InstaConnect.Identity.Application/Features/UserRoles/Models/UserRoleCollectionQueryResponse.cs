namespace InstaConnect.Identity.Application.Features.UserRoles.Models;

public record UserRoleCollectionQueryResponse(
	UserQueryResponse? User,
	ICollection<UserRoleQueryResponse> UserRoles,
	int Page,
	int PageSize,
	long TotalCount,
	bool HasNextPage,
	bool HasPreviousPage) : ICollectionQueryResponse;
