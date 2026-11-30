
namespace InstaConnect.Posts.Domain.Features.PostLikes.Models.Requests;

public record PostLikeNotificationRequest(
		string Id,
		string UserId,
		UserNotificationRequest User,
		PostNotificationRequest Post,
		DateTimeOffset CreatedAtUtc);
