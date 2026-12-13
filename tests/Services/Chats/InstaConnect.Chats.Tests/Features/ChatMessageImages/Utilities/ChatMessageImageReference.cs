using InstaConnect.Chats.Domain.Features.ChatMessageImages.Extensions;

namespace InstaConnect.Chats.Tests.Features.ChatMessageImages.Utilities;

public static class ChatMessageImageReference
{
	extension(ICollection<ChatMessageImage> chatMessageImages)
	{
		public ChatMessageImage FirstNot(ChatMessageImage chatMessageImage)
		{
			return chatMessageImages.First(c => c.Id != chatMessageImage.Id);
		}

		public ChatMessageImage FirstByNotChatMessage(ChatMessage chatMessage)
		{
			return chatMessageImages.First(c => c.Id.Id != chatMessage.Id);
		}
	}

	extension(ICollection<ChatMessage> chatMessages)
	{
		public ICollection<ChatMessage> SetChatMessageImages()
		{
			foreach (var chatMessage in chatMessages)
			{
				chatMessage.SetChatMessageImages();
			}

			return chatMessages;
		}
	}

	extension(ChatMessage? chatMessage)
	{
		public ChatMessage? SetChatMessageImages()
		{
			chatMessage?.ChatMessageImages.AddChatMessage(chatMessage);

			return chatMessage;
		}
	}
}
