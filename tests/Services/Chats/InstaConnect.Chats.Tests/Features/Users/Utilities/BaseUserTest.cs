using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Responses;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.Responses;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Builders;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Utilities;
using InstaConnect.Chats.Tests.Features.ChatMessages.Builders;
using InstaConnect.Chats.Tests.Features.Chats.Builders;
using InstaConnect.Chats.Tests.Features.Users.Builders;

namespace InstaConnect.Chats.Tests.Features.Users.Utilities;

public abstract class BaseUserTest : BaseTest
{
	protected UserBuilderFactory ParticipantOneBuilderFactory { get; }
	protected UserBuilder ParticipantOneBuilder { get; }
	protected User ParticipantOne { get; }
	protected ICollection<User> ParticipantOnes { get; }

	protected UserIdBuilderFactory ParticipantOneIdBuilderFactory { get; }
	protected UserIdBuilder ParticipantOneIdBuilder { get; }
	protected UserId ParticipantOneId { get; }

	protected UserIdRangeBuilderFactory ParticipantOneIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder ParticipantOneIdRangeBuilder { get; }
	protected ICollection<UserId> ParticipantOneIds { get; }

	protected UserBuilderFactory ParticipantTwoBuilderFactory { get; }
	protected UserBuilder ParticipantTwoBuilder { get; }
	protected User ParticipantTwo { get; }
	protected ICollection<User> ParticipantTwos { get; }

	protected UserIdBuilderFactory ParticipantTwoIdBuilderFactory { get; }
	protected UserIdBuilder ParticipantTwoIdBuilder { get; }
	protected UserId ParticipantTwoId { get; }

	protected UserIdRangeBuilderFactory ParticipantTwoIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder ParticipantTwoIdRangeBuilder { get; }
	protected ICollection<UserId> ParticipantTwoIds { get; }

	protected ChatBuilderFactory ChatBuilderFactory { get; }
	protected ChatBuilder ChatBuilder { get; }
	protected Chat Chat { get; }
	protected ICollection<Chat> Chats { get; }
	protected ChatBuilder InvertedChatBuilder { get; }
	protected Chat InvertedChat { get; }
	protected ICollection<Chat> InvertedChats { get; }

	protected ChatIdBuilderFactory ChatIdBuilderFactory { get; }
	protected ChatIdBuilder ChatIdBuilder { get; }
	protected ChatId ChatId { get; }
	protected ChatIdBuilder InvertedChatIdBuilder { get; }
	protected ChatId InvertedChatId { get; }

	protected ChatIdRangeBuilderFactory ChatIdRangeBuilderFactory { get; }
	protected ChatIdRangeBuilder ChatIdRangeBuilder { get; }
	protected ICollection<ChatId> ChatIds { get; }
	protected ChatIdRangeBuilder InvertedChatIdRangeBuilder { get; }
	protected ICollection<ChatId> InvertedChatIds { get; }

	protected ChatMessageBuilderFactory ChatMessageBuilderFactory { get; }
	protected ChatMessageBuilder ChatMessageBuilder { get; }
	protected ChatMessage ChatMessage { get; }
	protected ICollection<ChatMessage> ChatMessages { get; }
	protected ChatMessage InvertedChatMessage { get; }

	protected ChatMessageIdBuilderFactory ChatMessageIdBuilderFactory { get; }
	protected ChatMessageIdBuilder ChatMessageIdBuilder { get; }
	protected ChatMessageId ChatMessageId { get; }
	protected ChatMessageIdBuilder InvertedChatMessageIdBuilder { get; }
	protected ChatMessageId InvertedChatMessageId { get; }

	protected ChatMessageIdRangeBuilderFactory ChatMessageIdRangeBuilderFactory { get; }
	protected ChatMessageIdRangeBuilder ChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> ChatMessageIds { get; }
	protected ChatMessageIdRangeBuilder InvertedChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> InvertedChatMessageIds { get; }

	protected ChatMessageImageBuilderFactory ChatMessageImageBuilderFactory { get; }
	protected ChatMessageImageBuilder ChatMessageImageBuilder { get; }
	protected ChatMessageImage ChatMessageImage { get; }
	protected ICollection<ChatMessageImage> ChatMessageImages { get; }

	protected ChatMessageImageIdBuilderFactory ChatMessageImageIdBuilderFactory { get; }
	protected ChatMessageImageIdBuilder ChatMessageImageIdBuilder { get; }
	protected ChatMessageImageId ChatMessageImageId { get; }

	protected ChatMessageImageIdRangeBuilderFactory ChatMessageImageIdRangeBuilderFactory { get; }
	protected ChatMessageImageIdRangeBuilder ChatMessageImageIdRangeBuilder { get; }
	protected ICollection<ChatMessageImageId> ChatMessageImageIds { get; }

	protected ICollection<Chat> ParticipantOneChats { get; }
	protected ChatIdRangeBuilderFactory ParticipantOneChatIdRangeBuilderFactory { get; }
	protected ChatIdRangeBuilder ParticipantOneChatIdRangeBuilder { get; }
	protected ICollection<ChatId> ParticipantOneChatIds { get; }
	protected ICollection<ChatResponse> ParticipantOneChatResponses { get; }

	protected ICollection<ChatMessage> ParticipantOneChatsChatMessages { get; }
	protected ChatMessageIdRangeBuilderFactory ParticipantOneChatsChatMessageIdRangeBuilderFactory { get; }
	protected ChatMessageIdRangeBuilder ParticipantOneChatsChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> ParticipantOneChatsChatMessageIds { get; }
	protected ICollection<ChatMessageResponse> ParticipantOneChatsChatMessageResponses { get; }

	protected ICollection<ChatMessageImage> ParticipantOneChatsChatMessagesChatMessageImages { get; }
	protected ChatMessageImageIdRangeBuilderFactory ParticipantOneChatsChatMessagesChatMessageImageIdRangeBuilderFactory { get; }
	protected ChatMessageImageIdRangeBuilder ParticipantOneChatsChatMessagesChatMessageImageIdRangeBuilder { get; }
	protected ICollection<ChatMessageImageId> ParticipantOneChatsChatMessagesChatMessageImageIds { get; }
	protected ICollection<ChatMessageImageResponse> ParticipantOneChatsChatMessagesChatMessageImageResponses { get; }

	protected ICollection<ChatMessage> ParticipantOneChatMessages { get; }
	protected ChatMessageIdRangeBuilderFactory ParticipantOneChatMessageIdRangeBuilderFactory { get; }
	protected ChatMessageIdRangeBuilder ParticipantOneChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> ParticipantOneChatMessageIds { get; }
	protected ICollection<ChatMessageResponse> ParticipantOneChatMessageResponses { get; }

	protected ICollection<ChatMessageImage> ParticipantOneChatMessagesChatMessageImages { get; }
	protected ChatMessageImageIdRangeBuilderFactory ParticipantOneChatMessagesChatMessageImageIdRangeBuilderFactory { get; }
	protected ChatMessageImageIdRangeBuilder ParticipantOneChatMessagesChatMessageImageIdRangeBuilder { get; }
	protected ICollection<ChatMessageImageId> ParticipantOneChatMessagesChatMessageImageIds { get; }
	protected ICollection<ChatMessageImageResponse> ParticipantOneChatMessagesChatMessageImageResponses { get; }

	protected BaseUserTest()
	{
		ParticipantOneBuilderFactory = new();
		ParticipantOneBuilder = ParticipantOneBuilderFactory.Create();
		ParticipantOne = ParticipantOneBuilder.Build();
		ParticipantOnes = ParticipantOne.Generate();

		ParticipantOneIdBuilderFactory = new();
		ParticipantOneIdBuilder = ParticipantOneIdBuilderFactory.Create(ParticipantOne.Id);
		ParticipantOneId = ParticipantOneIdBuilder.Build();

		ParticipantOneIdRangeBuilderFactory = new();
		ParticipantOneIdRangeBuilder = ParticipantOneIdRangeBuilderFactory.Create(ParticipantOnes.Ids);
		ParticipantOneIds = ParticipantOneIdRangeBuilder.Build();

		ParticipantTwoBuilderFactory = new();
		ParticipantTwoBuilder = ParticipantTwoBuilderFactory.Create();
		ParticipantTwo = ParticipantTwoBuilder.Build();
		ParticipantTwos = ParticipantTwo.Generate();

		ParticipantTwoIdBuilderFactory = new();
		ParticipantTwoIdBuilder = ParticipantTwoIdBuilderFactory.Create(ParticipantTwo.Id);
		ParticipantTwoId = ParticipantTwoIdBuilder.Build();

		ParticipantTwoIdRangeBuilderFactory = new();
		ParticipantTwoIdRangeBuilder = ParticipantTwoIdRangeBuilderFactory.Create(ParticipantTwos.Ids);
		ParticipantTwoIds = ParticipantTwoIdRangeBuilder.Build();

		ChatBuilderFactory = new();
		ChatBuilder = ChatBuilderFactory.Create(ParticipantOne, ParticipantTwo);
		Chat = ChatBuilder.BuildAttached();
		Chats = Chat.GenerateAttached(ParticipantOnes, ParticipantTwos);
		InvertedChatBuilder = ChatBuilderFactory.Create(ParticipantTwo, ParticipantOne);
		InvertedChat = InvertedChatBuilder.BuildAttached();
		InvertedChats = InvertedChat.GenerateAttached(ParticipantTwos, ParticipantOnes);

		ChatIdBuilderFactory = new();
		ChatIdBuilder = ChatIdBuilderFactory.Create(Chat.Id);
		ChatId = ChatIdBuilder.Build();
		InvertedChatIdBuilder = ChatIdBuilderFactory.Create(InvertedChat.Id);
		InvertedChatId = InvertedChatIdBuilder.Build();

		ChatIdRangeBuilderFactory = new();
		ChatIdRangeBuilder = ChatIdRangeBuilderFactory.Create(Chats.Ids);
		ChatIds = ChatIdRangeBuilder.Build();
		InvertedChatIdRangeBuilder = ChatIdRangeBuilderFactory.Create(InvertedChats.Ids);
		InvertedChatIds = InvertedChatIdRangeBuilder.Build();

		ChatMessageBuilderFactory = new();
		ChatMessageBuilder = ChatMessageBuilderFactory.Create(Chat);
		ChatMessage = ChatMessageBuilder.BuildAttached();
		ChatMessages = ChatMessage.GenerateAttached(Chats);

		ChatMessageIdBuilderFactory = new();
		ChatMessageIdBuilder = ChatMessageIdBuilderFactory.Create(ChatMessage.Id);
		ChatMessageId = ChatMessageIdBuilder.Build();
		InvertedChatMessageIdBuilder = ChatMessageIdBuilderFactory.Create(ChatMessage.Id).WithParticipantOneId(ParticipantTwoId).WithParticipantTwoId(ParticipantOneId);
		InvertedChatMessageId = InvertedChatMessageIdBuilder.Build();

		ChatMessageIdRangeBuilderFactory = new();
		ChatMessageIdRangeBuilder = ChatMessageIdRangeBuilderFactory.Create(ChatMessages.Ids);
		ChatMessageIds = ChatMessageIdRangeBuilder.Build();
		InvertedChatMessageIdRangeBuilder = ChatMessageIdRangeBuilderFactory.Create([.. ChatMessageIds.Select(id => ChatMessageIdBuilderFactory.Create(id).WithParticipantOneId(id.Id.ParticipantTwoId).WithParticipantTwoId(id.Id.ParticipantOneId).Build())]);
		InvertedChatMessageIds = InvertedChatMessageIdRangeBuilder.Build();

		ChatMessageImageBuilderFactory = new();
		ChatMessageImageBuilder = ChatMessageImageBuilderFactory.Create(ChatMessage);
		ChatMessageImage = ChatMessageImageBuilder.BuildAttached();
		ChatMessageImages = ChatMessageImage.GenerateAttached(ChatMessages);
		InvertedChatMessage = ChatMessageBuilderFactory.Create(ChatMessage).WithSender(ParticipantTwo).Build();

		ChatMessageImageIdBuilderFactory = new();
		ChatMessageImageIdBuilder = ChatMessageImageIdBuilderFactory.Create(ChatMessageImage.Id);
		ChatMessageImageId = ChatMessageImageIdBuilder.Build();

		ChatMessageImageIdRangeBuilderFactory = new();
		ChatMessageImageIdRangeBuilder = ChatMessageImageIdRangeBuilderFactory.Create(ChatMessageImages.Ids);
		ChatMessageImageIds = ChatMessageImageIdRangeBuilder.Build();

		ParticipantOneChats = [.. ParticipantOne.Chats];
		ParticipantOneChatIdRangeBuilderFactory = new();
		ParticipantOneChatIdRangeBuilder = ParticipantOneChatIdRangeBuilderFactory.Create(ParticipantOneChats.Ids);
		ParticipantOneChatIds = ParticipantOneChatIdRangeBuilder.Build();
		ParticipantOneChatResponses = ParticipantOneChats.ToFullResponse();

		ParticipantOneChatsChatMessages = ParticipantOne.Chats.ChatMessages;
		ParticipantOneChatsChatMessageIdRangeBuilderFactory = new();
		ParticipantOneChatsChatMessageIdRangeBuilder = ParticipantOneChatsChatMessageIdRangeBuilderFactory.Create(ParticipantOneChatsChatMessages.Ids);
		ParticipantOneChatsChatMessageIds = ParticipantOneChatsChatMessageIdRangeBuilder.Build();
		ParticipantOneChatsChatMessageResponses = ParticipantOneChatsChatMessages.ToFullResponse();

		ParticipantOneChatsChatMessagesChatMessageImages = ParticipantOne.Chats.ChatMessages.ChatMessageImages;
		ParticipantOneChatsChatMessagesChatMessageImageIdRangeBuilderFactory = new();
		ParticipantOneChatsChatMessagesChatMessageImageIdRangeBuilder = ParticipantOneChatsChatMessagesChatMessageImageIdRangeBuilderFactory.Create(ParticipantOneChatsChatMessagesChatMessageImages.Ids);
		ParticipantOneChatsChatMessagesChatMessageImageIds = ParticipantOneChatsChatMessagesChatMessageImageIdRangeBuilder.Build();
		ParticipantOneChatsChatMessagesChatMessageImageResponses = ParticipantOneChatsChatMessagesChatMessageImages.ToFullResponse();

		ParticipantOneChatMessages = [.. ParticipantOne.ChatMessages];
		ParticipantOneChatMessageIdRangeBuilderFactory = new();
		ParticipantOneChatMessageIdRangeBuilder = ParticipantOneChatMessageIdRangeBuilderFactory.Create(ParticipantOneChatMessages.Ids);
		ParticipantOneChatMessageIds = ParticipantOneChatMessageIdRangeBuilder.Build();
		ParticipantOneChatMessageResponses = ParticipantOneChatMessages.ToFullResponse();

		ParticipantOneChatMessagesChatMessageImages = ParticipantOne.ChatMessages.ChatMessageImages;
		ParticipantOneChatMessagesChatMessageImageIdRangeBuilderFactory = new();
		ParticipantOneChatMessagesChatMessageImageIdRangeBuilder = ParticipantOneChatMessagesChatMessageImageIdRangeBuilderFactory.Create(ParticipantOneChatMessagesChatMessageImages.Ids);
		ParticipantOneChatMessagesChatMessageImageIds = ParticipantOneChatMessagesChatMessageImageIdRangeBuilder.Build();
		ParticipantOneChatMessagesChatMessageImageResponses = ParticipantOneChatMessagesChatMessageImages.ToFullResponse();
	}
}
