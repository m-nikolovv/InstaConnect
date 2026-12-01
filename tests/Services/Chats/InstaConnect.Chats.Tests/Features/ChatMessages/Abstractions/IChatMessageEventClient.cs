using InstaConnect.Chats.Events.Features.ChatMessages.Models;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Abstractions;

public interface IChatMessageEventClient
{
	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);

	public Task<ChatMessageAddedEventRequest> PublishedAddedAsync(CancellationToken cancellationToken);

	public Task<ChatMessageUpdatedEventRequest> PublishedUpdatedAsync(CancellationToken cancellationToken);

	public Task<ChatMessageDeletedEventRequest> PublishedDeletedAsync(CancellationToken cancellationToken);
}
