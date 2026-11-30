namespace InstaConnect.Identity.Domain.Features.UserClaims.Models.Requests;

public record UserClaimNotificationRequest(
	string Id,
	string Claim,
	UserNotificationRequest User,
	DateTimeOffset CreatedAtUtc);
