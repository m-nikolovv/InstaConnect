using InstaConnect.Chats.Events.Features.ChatMessages.Models;
using InstaConnect.Common.Infrastructure.Features.Events.Utilities;

namespace InstaConnect.Chats.Infrastructure.Features.ChatMessages.Extensions;

public static class ChatMessageEventRequestExtensions
{
	extension(ChatMessageEventRequest chatMessage)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(chatMessage.ParticipantOneId, chatMessage.ParticipantTwoId, chatMessage.MessageId);
		}
	}
}
