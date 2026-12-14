using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.ValueObjects;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Controllers.v1;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public ChatMessageCommandController GetChatMessageCommandController()
		{
			return serviceProvider.GetRequiredService<ChatMessageCommandController>();
		}

		public ChatMessageQueryController GetChatMessageQueryController()
		{
			return serviceProvider.GetRequiredService<ChatMessageQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public ChatMessageCommandController GetChatMessageCommandController()
		{
			return serviceScope.ServiceProvider.GetChatMessageCommandController();
		}

		public ChatMessageQueryController GetChatMessageQueryController()
		{
			return serviceScope.ServiceProvider.GetChatMessageQueryController();
		}

		internal async Task<ChatMessage?> GetByIdAsync(
		ChatMessageIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new ChatMessageId(
							   new(
								   new(id.ParticipantOneId),
								   new(id.ParticipantTwoId)),
							   id.MessageId),
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			AddChatMessageApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			UpdateChatMessageApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			ActionResult<AddChatMessageApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			ActionResult<UpdateChatMessageApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			GetCurrentChatMessageByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.CurrentUserId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
