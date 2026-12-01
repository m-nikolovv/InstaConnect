namespace InstaConnect.Chats.Events.Features.ChatMessages.Models;

public record ChatMessageDeletedEventRequest(ChatMessageEventRequest ChatMessage) : IEventRequest;
