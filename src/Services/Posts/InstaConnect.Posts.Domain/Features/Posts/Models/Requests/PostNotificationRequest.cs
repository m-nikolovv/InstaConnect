using InstaConnect.Posts.Domain.Features.PostImages.Models.Requests;

namespace InstaConnect.Posts.Domain.Features.Posts.Models.Requests;

public record PostNotificationRequest(
		string Id,
		string UserId,
		string Title,
		string Content,
		string Summary,
		UserNotificationRequest User,
		ICollection<PostImageNotificationRequest> PostImages,
		DateTimeOffset CreatedAtUtc,
		DateTimeOffset UpdatedAtUtc);
