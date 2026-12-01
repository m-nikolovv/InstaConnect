using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessageImages.Utilities;

public static class ChatMessageImageSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task SetupAddChatMessageImageCacheAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageImageCacheAsync(chatMessage, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}

		public async Task SetupDeleteChatMessageImageCacheAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatMessageImageCacheAsync(chatMessage, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}
	}
}
