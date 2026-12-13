using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Responses;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Builders;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Utilities;
using InstaConnect.Chats.Tests.Features.ChatMessages.Builders;
using InstaConnect.Chats.Tests.Features.Chats.Builders;
using InstaConnect.Chats.Tests.Features.Users.Builders;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageTest : BaseTest
{
	protected UserBuilderFactory ParticipantOneBuilderFactory { get; }
	protected UserBuilder ParticipantOneBuilder { get; }
	protected User ParticipantOne { get; }
	protected ICollection<User> ParticipantOnes { get; }

	protected UserIdBuilderFactory ParticipantOneIdBuilderFactory { get; }
	protected UserIdBuilder ParticipantOneIdBuilder { get; }
	protected UserId ParticipantOneId { get; }

	protected UserBuilderFactory ParticipantTwoBuilderFactory { get; }
	protected UserBuilder ParticipantTwoBuilder { get; }
	protected User ParticipantTwo { get; }
	protected ICollection<User> ParticipantTwos { get; }

	protected UserIdBuilderFactory ParticipantTwoIdBuilderFactory { get; }
	protected UserIdBuilder ParticipantTwoIdBuilder { get; }
	protected UserId ParticipantTwoId { get; }

	protected ChatBuilderFactory ChatBuilderFactory { get; }
	protected ChatBuilder ChatBuilder { get; }
	protected Chat Chat { get; }
	protected ICollection<Chat> Chats { get; }

	protected ChatIdBuilderFactory ChatIdBuilderFactory { get; }
	protected ChatIdBuilder ChatIdBuilder { get; }
	protected ChatId ChatId { get; }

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

	protected ChatMessageImageBuilderFactory ChatMessageImageBuilderFactory { get; }
	protected ChatMessageImageBuilder ChatMessageImageBuilder { get; }
	protected ChatMessageImage ChatMessageImage { get; }
	protected ICollection<ChatMessageImage> ChatMessageImages { get; }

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
		ParticipantOneBuilderFactory = new();
		ParticipantOneBuilder = ParticipantOneBuilderFactory.Create();
		ParticipantOne = ParticipantOneBuilder.Build();
		ParticipantOnes = ParticipantOne.Generate();

		ParticipantOneIdBuilderFactory = new();
		ParticipantOneIdBuilder = ParticipantOneIdBuilderFactory.Create(ParticipantOne.Id);
		ParticipantOneId = ParticipantOneIdBuilder.Build();

		ParticipantTwoBuilderFactory = new();
		ParticipantTwoBuilder = ParticipantTwoBuilderFactory.Create();
		ParticipantTwo = ParticipantTwoBuilder.Build();
		ParticipantTwos = ParticipantTwo.Generate();

		ParticipantTwoIdBuilderFactory = new();
		ParticipantTwoIdBuilder = ParticipantTwoIdBuilderFactory.Create(ParticipantTwo.Id);
		ParticipantTwoId = ParticipantTwoIdBuilder.Build();

		ChatBuilderFactory = new();
		ChatBuilder = ChatBuilderFactory.Create(ParticipantOne, ParticipantTwo);
		Chat = ChatBuilder.BuildAttached();
		Chats = Chat.GenerateAttached(ParticipantOnes, ParticipantTwos);

		ChatIdBuilderFactory = new();
		ChatIdBuilder = ChatIdBuilderFactory.Create(Chat.Id);
		ChatId = ChatIdBuilder.Build();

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
		ChatMessageIdRangeBuilder = ChatMessageIdRangeBuilderFactory.Create([.. ChatMessages.Select(c => c.Id)]);
		ChatMessageIds = ChatMessageIdRangeBuilder.Build();

		ChatMessageImageBuilderFactory = new();
		ChatMessageImageBuilder = ChatMessageImageBuilderFactory.Create(ChatMessage);
		ChatMessageImage = ChatMessageImageBuilder.BuildAttached();
		ChatMessageImages = ChatMessageImage.GenerateAttached(ChatMessages);
		InvertedChatMessage = ChatMessageBuilderFactory.Create(ChatMessage).WithSender(ParticipantTwo).Build();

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
