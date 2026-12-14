namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

public record UserRoleResponse(
	UserRoleId Id,
	UserResponse? User,
	DateTimeOffset CreatedAtUtc) : IEntityResponse;
