namespace InstaConnect.Chats.Tests.Features.ChatMessageImages.Utilities;

public static class ChatMessageImageGenerator
{
	extension(ChatMessageImage baseChatMessageImage)
	{
		public ICollection<ChatMessageImage> GenerateAttached(IEnumerable<ChatMessage> chatMessages)
		{
			var chatMessageImages = baseChatMessageImage.Generate(chatMessages);

			foreach (var chatMessageImage in chatMessageImages.Where(c => c != baseChatMessageImage))
			{
				chatMessageImage.ChatMessage!.AddChatMessageImage(chatMessageImage);
			}

			return chatMessageImages;
		}

		public ICollection<ChatMessageImage> Generate(IEnumerable<ChatMessage> chatMessages)
		{
			return [.. chatMessages
				.SelectMany(chatMessage =>
					Enumerable.Range(default, ChatMessageImageDataFaker.GetImagesCount()).Select(_ =>
					{
						var chatMessageImage = new ChatMessageImage(
							new(chatMessage.Id, ChatMessageImageDataFaker.GetImageId()),
							new(ChatMessageImageDataFaker.GetUrl()),
							ChatMessageImageDataFaker.GetCreatedAtUtc());

						chatMessageImage.AddChatMessage(chatMessage);

						return chatMessageImage;
					}))
				.Prepend(baseChatMessageImage)
				.GroupBy(chatMessageImage => chatMessageImage.Id.Id)
				.SelectMany(chatMessageImages => chatMessageImages.Take(ChatMessageImageDataFaker.GetImagesCount()))];
		}
	}
}
