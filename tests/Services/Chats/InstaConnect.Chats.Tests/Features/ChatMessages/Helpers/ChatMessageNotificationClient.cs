using InstaConnect.Chats.Presentation.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Tests.Features.ChatMessages.Abstractions;
using InstaConnect.Common.Tests.Features.Abstractions;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Helpers;

public class ChatMessageNotificationClient : IChatMessageNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public ChatMessageNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<ChatMessageAddedNotificationRequest>(nameof(IChatMessageHubClient.Added))
			.On<ChatMessageUpdatedNotificationRequest>(nameof(IChatMessageHubClient.Updated))
			.On<ChatMessageDeletedNotificationRequest>(nameof(IChatMessageHubClient.Deleted));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<ChatMessageAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<ChatMessageAddedNotificationRequest>(cancellationToken);
	}

	public async Task<ChatMessageUpdatedNotificationRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<ChatMessageUpdatedNotificationRequest>(cancellationToken);
	}

	public async Task<ChatMessageDeletedNotificationRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<ChatMessageDeletedNotificationRequest>(cancellationToken);
	}
}
