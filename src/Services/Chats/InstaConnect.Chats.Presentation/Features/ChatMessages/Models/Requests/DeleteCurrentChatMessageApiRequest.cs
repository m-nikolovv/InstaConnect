namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Requests;

public record DeleteCurrentChatMessageApiRequest(
	[UserIdFromClaim] string ParticipantOneId,
	[FromRoute] string ParticipantTwoId,
	[FromRoute] string MessageId
);
