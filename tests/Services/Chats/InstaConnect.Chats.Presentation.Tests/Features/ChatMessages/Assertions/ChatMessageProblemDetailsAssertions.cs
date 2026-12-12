using InstaConnect.Chats.Domain.Features.ChatMessages.Utilities;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Assertions;

public static class ChatMessageProblemDetailsAssertions
{
	extension(ApplicationProblemDetails problemDetails)
	{
		public void ShouldSatisfyChatNotFound(
			AddChatMessageApiRequest request)
		{
			problemDetails.ShouldSatisfyChatNotFound(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId);
		}

		public void ShouldSatisfyChatNotFound(
			UpdateChatMessageApiRequest request)
		{
			problemDetails.ShouldSatisfyChatNotFound(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId);
		}

		public void ShouldSatisfyChatNotFound(
			DeleteCurrentChatMessageApiRequest request)
		{
			problemDetails.ShouldSatisfyChatNotFound(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId);
		}

		public void ShouldSatisfyChatNotFound(
			GetCurrentChatMessageByIdApiRequest request)
		{
			problemDetails.ShouldSatisfyChatNotFound(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId);
		}

		public void ShouldSatisfyChatNotFound(
			GetAllCurrentChatMessagesApiRequest request)
		{
			problemDetails.ShouldSatisfyChatNotFound(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId);
		}

		public void ShouldSatisfyChatMessageNotFound(
			UpdateChatMessageApiRequest request)
		{
			problemDetails.ShouldSatisfyChatMessageNotFound(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				r => r.MessageId);
		}

		public void ShouldSatisfyChatMessageNotFound(
			DeleteCurrentChatMessageApiRequest request)
		{
			problemDetails.ShouldSatisfyChatMessageNotFound(
				request,
				r => r.ParticipantOneId,
				r => r.ParticipantTwoId,
				r => r.MessageId);
		}

		public void ShouldSatisfyChatMessageNotFound(
			GetCurrentChatMessageByIdApiRequest request)
		{
			problemDetails.ShouldSatisfyChatMessageNotFound(
				request,
				r => r.CurrentUserId,
				r => r.ParticipantTwoId,
				r => r.MessageId);
		}

		internal void ShouldSatisfyChatMessageNotFound<TRequest>(
			TRequest request,
			Func<TRequest, string> participantOneIdPropertyExpression,
			Func<TRequest, string> participantTwoIdPropertyExpression,
			Func<TRequest, string> messageIdPropertyExpression)
		{
			problemDetails.ShouldSatisfyNotFound(ChatMessageExceptionErrorMessages.GetNotFoundMessage(new(new(new(participantOneIdPropertyExpression(request)), new(participantTwoIdPropertyExpression(request))), messageIdPropertyExpression(request))));
		}
	}
}
