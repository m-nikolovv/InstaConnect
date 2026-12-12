namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

public record UserRoleNotificationRequest(
	string Id,
	string Role,
	UserNotificationRequest User,
	DateTimeOffset CreatedAtUtc);
