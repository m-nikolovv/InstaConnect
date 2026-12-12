using InstaConnect.Chats.Presentation.Features.Chats.Controllers.v1;
using InstaConnect.Chats.Tests.Features.Chats.Assertions;
using InstaConnect.Chats.Tests.Features.Users.Assertions;

namespace InstaConnect.Chats.Presentation.Tests.Features.Chats.Assertions;

public static class ChatExceptionAssertions
{
	extension(ChatCommandController controller)
	{
		public async Task ShouldThrowParticipantOneNotFoundExceptionAsync(
			AddChatApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.AddAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.ParticipantOneId,
				cancellationToken);
		}

		public async Task ShouldThrowParticipantTwoNotFoundExceptionAsync(
			AddChatApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.AddAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Body.ParticipantTwoId,
				cancellationToken);
		}

		public async Task ShouldThrowChatAlreadyExistsExceptionAsync(
			AddChatApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.AddAsync(request, cancellationToken);

			await func.ShouldThrowChatAlreadyExistsExceptionAsync(
				request,
				r => r.ParticipantOneId,
				r => r.Body.ParticipantTwoId,
				cancellationToken);
		}
	}

	extension(ChatQueryController controller)
	{
		public async Task ShouldThrowParticipantOneNotFoundExceptionAsync(
			GetAllCurrentChatsApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.GetAllCurrentAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.CurrentUserId,
				cancellationToken);
		}

		public async Task ShouldThrowChatNotFoundExceptionAsync(
			GetCurrentChatByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.GetCurrentByIdAsync(request, cancellationToken);

			await func.ShouldThrowChatNotFoundExceptionAsync(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId,
				cancellationToken);
		}
	}
}
