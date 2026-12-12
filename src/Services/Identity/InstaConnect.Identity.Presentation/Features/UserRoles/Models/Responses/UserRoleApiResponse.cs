namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Responses;

public record UserRoleApiResponse(
	string Id,
	Role Role,
	UserApiResponse? User,
	DateTimeOffset CreatedAtUtc);
