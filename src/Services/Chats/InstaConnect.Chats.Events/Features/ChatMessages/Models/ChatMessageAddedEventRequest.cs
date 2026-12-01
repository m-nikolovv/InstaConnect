namespace InstaConnect.Chats.Events.Features.ChatMessages.Models;

public record ChatMessageAddedEventRequest(ChatMessageEventRequest ChatMessage) : IEventRequest;
