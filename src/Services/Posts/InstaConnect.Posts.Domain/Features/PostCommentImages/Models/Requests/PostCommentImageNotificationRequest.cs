namespace InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Requests;

public record PostCommentImageNotificationRequest(
		string Id,
		string CommentId,
		string ImageId,
		string Url,
		DateTimeOffset CreatedAtUtc);
