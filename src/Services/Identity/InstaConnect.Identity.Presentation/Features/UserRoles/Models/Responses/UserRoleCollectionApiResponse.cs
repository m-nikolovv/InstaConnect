namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Responses;

public record UserRoleCollectionApiResponse(
	UserApiResponse? User,
	ICollection<UserRoleApiResponse> UserRoles,
	int Page,
	int PageSize,
	long TotalCount,
	bool HasNextPage,
	bool HasPreviousPage) : ICollectionApiResponse;
