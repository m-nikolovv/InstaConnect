namespace InstaConnect.Chats.Tests.Features.Chats.Abstractions;

public interface IChatNotificationClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<ChatAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken);
}
