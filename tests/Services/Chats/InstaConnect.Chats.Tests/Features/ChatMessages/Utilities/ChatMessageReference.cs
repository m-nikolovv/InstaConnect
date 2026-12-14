namespace InstaConnect.Chats.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageReference
{
	extension(ICollection<ChatMessage> chatMessages)
	{
		public ICollection<ChatMessage> SetSender()
		{
			foreach (var chatMessage in chatMessages)
			{
				chatMessage.SetSender();
			}

			return chatMessages;
		}

		public ICollection<ChatMessage> SetChat()
		{
			foreach (var chatMessage in chatMessages)
			{
				chatMessage.SetChat();
			}

			return chatMessages;
		}

		public ICollection<ChatMessageImage> ChatMessageImages => [.. chatMessages.SelectMany(c => c.ChatMessageImages)];

		public ChatMessage FirstNot(ChatMessage chatMessage)
		{
			return chatMessages.First(c => c.Id != chatMessage.Id);
		}

		public ChatMessage FirstByChatAndNotSender(Chat chat, User sender)
		{
			return chatMessages.First(c => c.Id.Id == chat.Id && c.SenderId != sender.Id);
		}

		public ChatMessage FirstBySenderAndNotChat(User sender, Chat chat)
		{
			return chatMessages.First(c => c.SenderId == sender.Id && c.Id.Id != chat.Id);
		}
	}

	extension(ChatMessage? chatMessage)
	{
		public ChatMessage? SetSender()
		{
			chatMessage?.Sender?.AddChatMessage(chatMessage);

			return chatMessage;
		}

		public ChatMessage? SetChat()
		{
			chatMessage?.Chat?.AddChatMessage(chatMessage);
			chatMessage?.Chat?.SetParticipantOne().SetParticipantTwo();

			return chatMessage;
		}
	}
}
