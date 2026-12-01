using InstaConnect.Chats.Events.Features.ChatMessages.Models;
using InstaConnect.Common.Infrastructure.Features.Events.Extensions;

using MassTransit;

namespace InstaConnect.Chats.Infrastructure.Features.ChatMessages.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapChatMessageEventProducer()
		{
			riderConfigurator
				.MapEventProducer<ChatMessageAddedEventRequest>(message => message.ChatMessage.GetKey())
				.MapEventProducer<ChatMessageUpdatedEventRequest>(message => message.ChatMessage.GetKey())
				.MapEventProducer<ChatMessageDeletedEventRequest>(message => message.ChatMessage.GetKey());

			return riderConfigurator;
		}
	}
}
