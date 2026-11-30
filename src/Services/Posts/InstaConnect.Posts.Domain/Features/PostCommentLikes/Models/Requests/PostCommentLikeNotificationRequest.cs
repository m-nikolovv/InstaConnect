
namespace InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Requests;

public record PostCommentLikeNotificationRequest(
	string Id,
	string CommentId,
	string UserId,
	UserNotificationRequest User,
	PostCommentNotificationRequest PostComment,
	DateTimeOffset CreatedAtUtc);
