using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Responses;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Builders;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Utilities;
using InstaConnect.Chats.Tests.Features.ChatMessages.Builders;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageTest : BaseChatsTest
{
	protected ICollection<ChatMessageImage> ChatMessageChatMessageImages { get; }
	protected ChatMessageImageIdRangeBuilderFactory ChatMessageChatMessageImageIdRangeBuilderFactory { get; }
	protected ChatMessageImageIdRangeBuilder ChatMessageChatMessageImageIdRangeBuilder { get; }
	protected ICollection<ChatMessageImageId> ChatMessageChatMessageImageIds { get; }
	protected ICollection<ChatMessageImageResponse> ChatMessageChatMessageImageResponses { get; }

	protected ICollection<ChatMessage> ChatChatMessages { get; }
	protected ChatMessageIdRangeBuilderFactory ChatChatMessageIdRangeBuilderFactory { get; }
	protected ChatMessageIdRangeBuilder ChatChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> ChatChatMessageIds { get; }
	protected ICollection<ChatMessageResponse> ChatChatMessageResponses { get; }

	protected BaseChatMessageTest()
	{
		ChatMessageChatMessageImages = [.. ChatMessage.ChatMessageImages];
		ChatMessageChatMessageImageIdRangeBuilderFactory = new();
		ChatMessageChatMessageImageIdRangeBuilder = ChatMessageChatMessageImageIdRangeBuilderFactory.Create([.. ChatMessageChatMessageImages.Select(c => c.Id)]);
		ChatMessageChatMessageImageIds = ChatMessageChatMessageImageIdRangeBuilder.Build();
		ChatMessageChatMessageImageResponses = ChatMessageChatMessageImages.ToFullResponse();

		ChatChatMessages = [.. Chat.ChatMessages];
		ChatChatMessageIdRangeBuilderFactory = new();
		ChatChatMessageIdRangeBuilder = ChatChatMessageIdRangeBuilderFactory.Create([.. ChatChatMessages.Select(c => c.Id)]);
		ChatChatMessageIds = ChatChatMessageIdRangeBuilder.Build();
		ChatChatMessageResponses = ChatChatMessages.ToFullResponse();
	}
}
