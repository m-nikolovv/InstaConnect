using InstaConnect.Chats.Presentation.Features.ChatMessages.Abstractions;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Requirements;

public record ChatMessageDeleteRequirement(string ParticipantTwoIdRouteKey, string MessageIdRouteKey) : IChatMessageOwnerRequirement;
