namespace InstaConnect.Chats.Presentation.Tests.Features.Chats.Builders;

public class GetAllCurrentChatsApiRequestBuilderFactory
{
	public GetAllCurrentChatsApiRequestBuilder Create(Chat chat)
	{
		return new(chat);
	}
}
