namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Builders;

public class DeleteCurrentChatMessageApiRequestBuilderFactory
{
	public DeleteCurrentChatMessageApiRequestBuilder Create(ChatMessage chatMessage)
	{
		return new(chatMessage);
	}
}
