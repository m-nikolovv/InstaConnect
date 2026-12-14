namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

public record UserRoleCollectionResponse(
	UserResponse? User,
	ICollection<UserRoleResponse> UserRoles,
	int Page,
	int PageSize,
	long TotalCount,
	bool HasNextPage,
	bool HasPreviousPage) : ICollectionResponse;
