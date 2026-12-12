using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Abstractions;

public interface IChatMessageOwnerRequirement : IAuthorizationRequirement
{
	public string ParticipantTwoIdRouteKey { get; }

	public string MessageIdRouteKey { get; }
}
