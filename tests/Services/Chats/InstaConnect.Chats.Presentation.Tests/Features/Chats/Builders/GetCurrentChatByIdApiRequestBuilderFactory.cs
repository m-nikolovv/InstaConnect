namespace InstaConnect.Chats.Presentation.Tests.Features.Chats.Builders;

public class GetCurrentChatByIdApiRequestBuilderFactory
{
	public GetCurrentChatByIdApiRequestBuilder Create(Chat chat)
	{
		return new(chat);
	}
}
