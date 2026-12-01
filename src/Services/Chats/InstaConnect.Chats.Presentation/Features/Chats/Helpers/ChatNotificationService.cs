using InstaConnect.Chats.Domain.Features.Chats.Abstractions;
using InstaConnect.Chats.Domain.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Features.Chats.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Chats.Presentation.Features.Chats.Helpers;

internal class ChatNotificationService : IChatNotificationService
{
	private readonly IHubContext<ChatHub, IChatHubClient> _hubContext;

	public ChatNotificationService(IHubContext<ChatHub, IChatHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(ChatAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.Chat.ParticipantOneId, request.Chat.ParticipantTwoId]).Added(request);
	}
}
