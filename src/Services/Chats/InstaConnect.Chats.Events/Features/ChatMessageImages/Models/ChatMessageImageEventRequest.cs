namespace InstaConnect.Chats.Events.Features.ChatMessageImages.Models;

public record ChatMessageImageEventRequest(
	string ParticipantOneId,
	string ParticipantTwoId,
	string MessageId,
	string ImageId,
	string Url,
	DateTimeOffset CreatedAtUtc);
