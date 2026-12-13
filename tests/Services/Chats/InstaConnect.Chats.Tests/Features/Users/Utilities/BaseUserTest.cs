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

	protected UserBuilderFactory ParticipantTwoBuilderFactory { get; }
	protected UserBuilder ParticipantTwoBuilder { get; }
	protected User ParticipantTwo { get; }
	protected ICollection<User> ParticipantTwos { get; }

	protected ChatBuilderFactory ChatBuilderFactory { get; }
	protected ChatBuilder ChatBuilder { get; }
	protected Chat Chat { get; }
	protected ICollection<Chat> Chats { get; }

	protected ChatMessageBuilderFactory ChatMessageBuilderFactory { get; }
	protected ChatMessageBuilder ChatMessageBuilder { get; }
	protected ChatMessage ChatMessage { get; }
	protected ICollection<ChatMessage> ChatMessages { get; }

	protected ChatMessageImageBuilderFactory ChatMessageImageBuilderFactory { get; }
	protected ChatMessageImageBuilder ChatMessageImageBuilder { get; }
	protected ChatMessageImage ChatMessageImage { get; }
	protected ICollection<ChatMessageImage> ChatMessageImages { get; }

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

		ParticipantTwoBuilderFactory = new();
		ParticipantTwoBuilder = ParticipantTwoBuilderFactory.Create();
		ParticipantTwo = ParticipantTwoBuilder.Build();
		ParticipantTwos = ParticipantTwo.Generate();

		ChatBuilderFactory = new();
		ChatBuilder = ChatBuilderFactory.Create(ParticipantOne, ParticipantTwo);
		Chat = ChatBuilder.BuildAttached();
		Chats = Chat.GenerateAttached(ParticipantOnes, ParticipantTwos);

		ChatMessageBuilderFactory = new();
		ChatMessageBuilder = ChatMessageBuilderFactory.Create(Chat);
		ChatMessage = ChatMessageBuilder.BuildAttached();
		ChatMessages = ChatMessage.GenerateAttached(Chats);

		ChatMessageImageBuilderFactory = new();
		ChatMessageImageBuilder = ChatMessageImageBuilderFactory.Create(ChatMessage);
		ChatMessageImage = ChatMessageImageBuilder.BuildAttached();
		ChatMessageImages = ChatMessageImage.GenerateAttached(ChatMessages);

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
