namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Builders;

public class GetAllCurrentChatMessagesApiRequestBuilderFactory
{
	public GetAllCurrentChatMessagesApiRequestBuilder Create(ChatMessage chatMessage, UserId currentUserId)
	{
		return new(chatMessage, currentUserId);
	}
}
