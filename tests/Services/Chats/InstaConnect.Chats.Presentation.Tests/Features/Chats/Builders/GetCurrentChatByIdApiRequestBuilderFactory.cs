namespace InstaConnect.Chats.Presentation.Tests.Features.Chats.Builders;

public class GetCurrentChatByIdApiRequestBuilderFactory
{
	public GetCurrentChatByIdApiRequestBuilder Create(Chat chat, UserId currentUserId)
	{
		return new(chat, currentUserId);
	}
}
