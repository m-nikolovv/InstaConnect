namespace InstaConnect.Chats.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageGenerator
{
	extension(ChatMessage baseChatMessage)
	{
		public ICollection<ChatMessage> GenerateAttached(IEnumerable<Chat> chats)
		{
			var chatMessages = baseChatMessage.Generate(chats);

			foreach (var chatMessage in chatMessages.Where(c => c != baseChatMessage))
			{
				chatMessage.Sender!.AddChatMessage(chatMessage);
				chatMessage.Chat!.AddChatMessage(chatMessage);
			}

			return chatMessages;
		}

		public ICollection<ChatMessage> Generate(IEnumerable<Chat> chats)
		{
			return [.. chats.SelectMany(chat =>
				 Enumerable.Range(default, ChatMessageDataFaker.GetChatMessagesCount()).Select(_ =>
				 {
					 var chatMessage = new ChatMessage(
						 new(chat.Id, ChatMessageDataFaker.GetId()),
						 chat.Id.ParticipantOneId,
						 ChatMessageDataFaker.GetContent(),
						 new(ChatMessageDataFaker.GetSummary()),
						 ChatMessageDataFaker.GetCreatedAtUtc(),
						 ChatMessageDataFaker.GetUpdatedAtUtc()
					 );

					 chatMessage.AddSender(chat.ParticipantOne);
					 chatMessage.AddChat(chat);

					 return chatMessage;
				 }))
				 .Concat(chats.SelectMany(chat =>
				 Enumerable.Range(default, ChatMessageDataFaker.GetChatMessagesCount()).Select(_ =>
				 {
					 var chatMessage = new ChatMessage(
						 new(chat.Id, ChatMessageDataFaker.GetId()),
						 chat.Id.ParticipantTwoId,
						 ChatMessageDataFaker.GetContent(),
						 new(ChatMessageDataFaker.GetSummary()),
						 ChatMessageDataFaker.GetCreatedAtUtc(),
						 ChatMessageDataFaker.GetUpdatedAtUtc()
					 );

					 chatMessage.AddSender(chat.ParticipantTwo);
					 chatMessage.AddChat(chat);

					 return chatMessage;
				 })))
				 .Prepend(baseChatMessage)
				 .GroupBy(chatMessage => (chatMessage.Id.Id, chatMessage.SenderId))
				 .SelectMany(chatMessages => chatMessages.Take(ChatMessageDataFaker.GetChatMessagesCount()))];
		}
	}
}
