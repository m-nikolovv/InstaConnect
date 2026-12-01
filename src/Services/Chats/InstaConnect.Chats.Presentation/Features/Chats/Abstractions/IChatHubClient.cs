using InstaConnect.Chats.Domain.Features.Chats.Models.Requests;

namespace InstaConnect.Chats.Presentation.Features.Chats.Abstractions;

public interface IChatHubClient
{
	public Task Added(ChatAddedNotificationRequest request);
}
