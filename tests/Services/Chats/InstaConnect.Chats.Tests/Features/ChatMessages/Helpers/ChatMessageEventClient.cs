using InstaConnect.Chats.Events.Features.ChatMessages.Models;
using InstaConnect.Chats.Tests.Features.ChatMessages.Abstractions;
using InstaConnect.Common.Tests.Features.Abstractions;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Helpers;

public class ChatMessageEventClient : IChatMessageEventClient
{
	private readonly IEventClient _eventClient;

	public ChatMessageEventClient(IEventClient eventClient)
	{
		_eventClient = eventClient;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _eventClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _eventClient.StopAsync(cancellationToken);
	}

	public async Task<ChatMessageAddedEventRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _eventClient.PublishedAsync<ChatMessageAddedEventRequest>(cancellationToken);
	}

	public async Task<ChatMessageUpdatedEventRequest> PublishedUpdatedAsync(CancellationToken cancellationToken)
	{
		return await _eventClient.PublishedAsync<ChatMessageUpdatedEventRequest>(cancellationToken);
	}

	public async Task<ChatMessageDeletedEventRequest> PublishedDeletedAsync(CancellationToken cancellationToken)
	{
		return await _eventClient.PublishedAsync<ChatMessageDeletedEventRequest>(cancellationToken);
	}
}
