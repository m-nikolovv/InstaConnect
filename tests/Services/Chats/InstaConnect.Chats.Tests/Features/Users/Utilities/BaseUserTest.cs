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
	protected UserBuilderFactory UserBuilderFactory { get; }
	protected UserBuilder UserBuilder { get; }
	protected User User { get; }
	protected ICollection<User> Users { get; }

	protected UserIdBuilderFactory UserIdBuilderFactory { get; }
	protected UserIdBuilder UserIdBuilder { get; }
	protected UserId UserId { get; }

	protected UserIdRangeBuilderFactory UserIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder UserIdRangeBuilder { get; }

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

	protected ICollection<Chat> UserChats { get; }
	protected ChatIdRangeBuilderFactory UserChatIdRangeBuilderFactory { get; }
	protected ChatIdRangeBuilder UserChatIdRangeBuilder { get; }
	protected ICollection<ChatId> UserChatIds { get; }
	protected ICollection<ChatResponse> UserChatResponses { get; }

	protected ICollection<ChatMessage> UserChatsChatMessages { get; }
	protected ChatMessageIdRangeBuilderFactory UserChatsChatMessageIdRangeBuilderFactory { get; }
	protected ChatMessageIdRangeBuilder UserChatsChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> UserChatsChatMessageIds { get; }
	protected ICollection<ChatMessageResponse> UserChatsChatMessageResponses { get; }

	protected ICollection<ChatMessageImage> UserChatsChatMessagesChatMessageImages { get; }
	protected ChatMessageImageIdRangeBuilderFactory UserChatsChatMessagesChatMessageImageIdRangeBuilderFactory { get; }
	protected ChatMessageImageIdRangeBuilder UserChatsChatMessagesChatMessageImageIdRangeBuilder { get; }
	protected ICollection<ChatMessageImageId> UserChatsChatMessagesChatMessageImageIds { get; }
	protected ICollection<ChatMessageImageResponse> UserChatsChatMessagesChatMessageImageResponses { get; }

	protected ICollection<ChatMessage> UserChatMessages { get; }
	protected ChatMessageIdRangeBuilderFactory UserChatMessageIdRangeBuilderFactory { get; }
	protected ChatMessageIdRangeBuilder UserChatMessageIdRangeBuilder { get; }
	protected ICollection<ChatMessageId> UserChatMessageIds { get; }
	protected ICollection<ChatMessageResponse> UserChatMessageResponses { get; }

	protected ICollection<ChatMessageImage> UserChatMessagesChatMessageImages { get; }
	protected ChatMessageImageIdRangeBuilderFactory UserChatMessagesChatMessageImageIdRangeBuilderFactory { get; }
	protected ChatMessageImageIdRangeBuilder UserChatMessagesChatMessageImageIdRangeBuilder { get; }
	protected ICollection<ChatMessageImageId> UserChatMessagesChatMessageImageIds { get; }
	protected ICollection<ChatMessageImageResponse> UserChatMessagesChatMessageImageResponses { get; }

	protected BaseUserTest()
	{
		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create();
		User = UserBuilder.Build();
		Users = User.Generate();

		UserIdBuilderFactory = new();
		UserIdBuilder = UserIdBuilderFactory.Create(User.Id);
		UserId = UserIdBuilder.Build();

		UserIdRangeBuilderFactory = new();
		UserIdRangeBuilder = UserIdRangeBuilderFactory.Create([.. Users.Select(p => p.Id)]);

		ParticipantTwoBuilderFactory = new();
		ParticipantTwoBuilder = ParticipantTwoBuilderFactory.Create();
		ParticipantTwo = ParticipantTwoBuilder.Build();
		ParticipantTwos = ParticipantTwo.Generate();

		ChatBuilderFactory = new();
		ChatBuilder = ChatBuilderFactory.Create(User, ParticipantTwo);
		Chat = ChatBuilder.BuildAttached();
		Chats = Chat.GenerateAttached(Users, ParticipantTwos);

		ChatMessageBuilderFactory = new();
		ChatMessageBuilder = ChatMessageBuilderFactory.Create(Chat);
		ChatMessage = ChatMessageBuilder.BuildAttached();
		ChatMessages = ChatMessage.GenerateAttached(Chats);

		ChatMessageImageBuilderFactory = new();
		ChatMessageImageBuilder = ChatMessageImageBuilderFactory.Create(ChatMessage);
		ChatMessageImage = ChatMessageImageBuilder.BuildAttached();
		ChatMessageImages = ChatMessageImage.GenerateAttached(ChatMessages);

		UserChats = [.. User.Chats];
		UserChatIdRangeBuilderFactory = new();
		UserChatIdRangeBuilder = UserChatIdRangeBuilderFactory.Create([.. UserChats.Select(c => c.Id)]);
		UserChatIds = UserChatIdRangeBuilder.Build();
		UserChatResponses = UserChats.ToFullResponse();

		UserChatsChatMessages = [.. User.Chats.SelectMany(c => c.ChatMessages)];
		UserChatsChatMessageIdRangeBuilderFactory = new();
		UserChatsChatMessageIdRangeBuilder = UserChatsChatMessageIdRangeBuilderFactory.Create([.. UserChatsChatMessages.Select(c => c.Id)]);
		UserChatsChatMessageIds = UserChatsChatMessageIdRangeBuilder.Build();
		UserChatsChatMessageResponses = UserChatsChatMessages.ToFullResponse();

		UserChatsChatMessagesChatMessageImages = [.. User.Chats.SelectMany(c => c.ChatMessages).SelectMany(c => c.ChatMessageImages)];
		UserChatsChatMessagesChatMessageImageIdRangeBuilderFactory = new();
		UserChatsChatMessagesChatMessageImageIdRangeBuilder = UserChatsChatMessagesChatMessageImageIdRangeBuilderFactory.Create([.. UserChatsChatMessagesChatMessageImages.Select(c => c.Id)]);
		UserChatsChatMessagesChatMessageImageIds = UserChatsChatMessagesChatMessageImageIdRangeBuilder.Build();
		UserChatsChatMessagesChatMessageImageResponses = UserChatsChatMessagesChatMessageImages.ToFullResponse();

		UserChatMessages = [.. User.ChatMessages];
		UserChatMessageIdRangeBuilderFactory = new();
		UserChatMessageIdRangeBuilder = UserChatMessageIdRangeBuilderFactory.Create([.. UserChatMessages.Select(c => c.Id)]);
		UserChatMessageIds = UserChatMessageIdRangeBuilder.Build();
		UserChatMessageResponses = UserChatMessages.ToFullResponse();

		UserChatMessagesChatMessageImages = [.. User.ChatMessages.SelectMany(c => c.ChatMessageImages)];
		UserChatMessagesChatMessageImageIdRangeBuilderFactory = new();
		UserChatMessagesChatMessageImageIdRangeBuilder = UserChatMessagesChatMessageImageIdRangeBuilderFactory.Create([.. UserChatMessagesChatMessageImages.Select(c => c.Id)]);
		UserChatMessagesChatMessageImageIds = UserChatMessagesChatMessageImageIdRangeBuilder.Build();
		UserChatMessagesChatMessageImageResponses = UserChatMessagesChatMessageImages.ToFullResponse();
	}
}
