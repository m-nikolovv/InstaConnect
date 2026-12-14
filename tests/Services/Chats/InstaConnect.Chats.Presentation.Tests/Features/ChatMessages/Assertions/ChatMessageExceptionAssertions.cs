using InstaConnect.Chats.Presentation.Features.ChatMessages.Controllers.v1;
using InstaConnect.Chats.Tests.Features.ChatMessages.Assertions;
using InstaConnect.Chats.Tests.Features.Chats.Assertions;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Assertions;

public static class ChatMessageExceptionAssertions
{
	extension(ChatMessageCommandController controller)
	{
		public async Task ShouldThrowChatNotFoundExceptionAsync(
			AddChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.AddAsync(request, cancellationToken);

			await func.ShouldThrowChatNotFoundExceptionAsync(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				cancellationToken);
		}

		public async Task ShouldThrowChatNotFoundExceptionAsync(
			UpdateChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.UpdateAsync(request, cancellationToken);

			await func.ShouldThrowChatNotFoundExceptionAsync(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				cancellationToken);
		}

		public async Task ShouldThrowChatNotFoundExceptionAsync(
			DeleteCurrentChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.DeleteCurrentAsync(request, cancellationToken);

			await func.ShouldThrowChatNotFoundExceptionAsync(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				cancellationToken);
		}

		public async Task ShouldThrowChatMessageNotFoundExceptionAsync(
			UpdateChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.UpdateAsync(request, cancellationToken);

			await func.ShouldThrowChatMessageNotFoundExceptionAsync(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				r => r.MessageId,
				cancellationToken);
		}

		public async Task ShouldThrowChatMessageNotFoundExceptionAsync(
			DeleteCurrentChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.DeleteCurrentAsync(request, cancellationToken);

			await func.ShouldThrowChatMessageNotFoundExceptionAsync(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				r => r.MessageId,
				cancellationToken);
		}
	}

	extension(ChatMessageQueryController controller)
	{
		public async Task ShouldThrowChatNotFoundExceptionAsync(
			GetCurrentChatMessageByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.GetCurrentByIdAsync(request, cancellationToken);

			await func.ShouldThrowChatNotFoundExceptionAsync(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId,
				cancellationToken);
		}

		public async Task ShouldThrowChatNotFoundExceptionAsync(
			GetAllCurrentChatMessagesApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.GetAllCurrentAsync(request, cancellationToken);

			await func.ShouldThrowChatNotFoundExceptionAsync(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId,
				cancellationToken);
		}

		public async Task ShouldThrowChatMessageNotFoundExceptionAsync(
			GetCurrentChatMessageByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.GetCurrentByIdAsync(request, cancellationToken);

			await func.ShouldThrowChatMessageNotFoundExceptionAsync(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId,
				r => r.MessageId,
				cancellationToken);
		}
	}
}
