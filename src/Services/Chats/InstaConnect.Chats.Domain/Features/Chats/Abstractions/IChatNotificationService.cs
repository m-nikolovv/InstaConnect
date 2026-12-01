namespace InstaConnect.Chats.Domain.Features.Chats.Abstractions;

public interface IChatNotificationService
{
	public Task AddedAsync(ChatAddedNotificationRequest request, CancellationToken cancellationToken);
}
