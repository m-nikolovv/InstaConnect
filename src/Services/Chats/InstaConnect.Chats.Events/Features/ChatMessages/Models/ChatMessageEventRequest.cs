using InstaConnect.Chats.Events.Features.ChatMessageImages.Models;
using InstaConnect.Chats.Events.Features.Chats.Models;

namespace InstaConnect.Chats.Events.Features.ChatMessages.Models;

public record ChatMessageEventRequest(
	string ParticipantOneId,
	string ParticipantTwoId,
	string MessageId,
	UserEventRequest Sender,
	ChatEventRequest Chat,
	ICollection<ChatMessageImageEventRequest> ChatMessageImages,
	string Content,
	string Summary,
	DateTimeOffset CreatedAtUtc,
	DateTimeOffset UpdatedAtUtc);
