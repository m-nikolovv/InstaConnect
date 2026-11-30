using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Requests;

namespace InstaConnect.Posts.Domain.Features.PostComments.Models.Requests;

public record PostCommentNotificationRequest(
		string Id,
		string CommentId,
		string UserId,
		string Content,
		string Summary,
		UserNotificationRequest User,
		PostNotificationRequest Post,
		ICollection<PostCommentImageNotificationRequest> PostCommentImages,
		DateTimeOffset CreatedAtUtc,
		DateTimeOffset UpdatedAtUtc);
