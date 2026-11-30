using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Requests;
using InstaConnect.Chats.Events.Features.ChatMessageImages.Models;
using InstaConnect.Chats.Events.Features.ChatMessages.Models;
using InstaConnect.Chats.Events.Features.Chats.Models;
using InstaConnect.Identity.Events.Features.Users;

namespace InstaConnect.Chats.Domain.Features.ChatMessages.Mappings;

internal class ChatMessageDomainMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<ChatMessage, ChatMessageNotificationRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.ParticipantOneId.Id,
				src.Id.Id.ParticipantTwoId.Id,
				src.Id.MessageId,
				src.Sender.Adapt<UserNotificationRequest>(config)!,
				src.Chat.Adapt<ChatNotificationRequest>(config)!,
				src.ChatMessageImages.Adapt<ICollection<ChatMessageImageNotificationRequest>>(config),
				src.Content,
				src.Summary.Value,
				src.CreatedAtUtc,
				src.UpdatedAtUtc));

		config.NewConfig<ChatMessage, ChatMessageEventRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.ParticipantOneId.Id,
				src.Id.Id.ParticipantTwoId.Id,
				src.Id.MessageId,
				src.Sender.Adapt<UserEventRequest>(config)!,
				src.Chat.Adapt<ChatEventRequest>(config)!,
				src.ChatMessageImages.Adapt<ICollection<ChatMessageImageEventRequest>>(config),
				src.Content,
				src.Summary.Value,
				src.CreatedAtUtc,
				src.UpdatedAtUtc));

		config.NewConfig<ChatMessage, ChatMessageAddedEventRequest>()
			.ConstructUsing(src => new(src.Adapt<ChatMessageEventRequest>(config)));

		config.NewConfig<ChatMessage, ChatMessageUpdatedEventRequest>()
			.ConstructUsing(src => new(src.Adapt<ChatMessageEventRequest>(config)));

		config.NewConfig<ChatMessage, ChatMessageDeletedEventRequest>()
			.ConstructUsing(src => new(src.Adapt<ChatMessageEventRequest>(config)));

		config.NewConfig<ChatMessage, ChatMessageAddedNotificationRequest>()
			.ConstructUsing(src => new(src.Adapt<ChatMessageNotificationRequest>(config)));

		config.NewConfig<ChatMessage, ChatMessageUpdatedNotificationRequest>()
			.ConstructUsing(src => new(src.Adapt<ChatMessageNotificationRequest>(config)));

		config.NewConfig<ChatMessage, ChatMessageDeletedNotificationRequest>()
			.ConstructUsing(src => new(src.Adapt<ChatMessageNotificationRequest>(config)));
	}
}
