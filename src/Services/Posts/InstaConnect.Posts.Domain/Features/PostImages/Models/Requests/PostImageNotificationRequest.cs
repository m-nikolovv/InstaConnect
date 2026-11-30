namespace InstaConnect.Posts.Domain.Features.PostImages.Models.Requests;

public record PostImageNotificationRequest(
		string Id,
		string ImageId,
		string Url,
		DateTimeOffset CreatedAtUtc);
