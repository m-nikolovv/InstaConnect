using InstaConnect.Common.Tests.Features.DataAttributes.FormFileCollections.Base;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Assertions;

public static class ChatMessageValidationProblemDetailsAssertions
{
	extension(ApplicationProblemDetails problemDetails)
	{
		public void ShouldSatisfyInvalidValidationForParticipantOneId(
			AddChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantOneId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantOneId(
			UpdateChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantOneId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantOneId(
			DeleteCurrentChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantOneId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantOneId(
			GetCurrentChatMessageByIdApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.CurrentUserId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantOneId(
			GetAllCurrentChatMessagesApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.CurrentUserId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantTwoId(
			UpdateChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantTwoId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantTwoId(
			DeleteCurrentChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantTwoId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantTwoId(
			GetCurrentChatMessageByIdApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantTwoId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantTwoId(
			GetAllCurrentChatMessagesApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantTwoId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForParticipantTwoId(
			AddChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.ParticipantTwoId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForMessageId(
			UpdateChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.MessageId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForMessageId(
			DeleteCurrentChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.MessageId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForMessageId(
			GetCurrentChatMessageByIdApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.MessageId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForContent(
			AddChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.Form.Content,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForContent(
			UpdateChatMessageApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.Body.Content,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForCurrentUserId(
			GetCurrentChatMessageByIdApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.CurrentUserId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForCurrentUserId(
			GetAllCurrentChatMessagesApiRequest request,
			IStringMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.CurrentUserId,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForPage(
			GetAllCurrentChatMessagesApiRequest request,
			IIntMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.Page,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForPageSize(
			GetAllCurrentChatMessagesApiRequest request,
			IIntMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.PageSize,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForSortOrder(
			GetAllCurrentChatMessagesApiRequest request,
			IEnumMessageTransformer<CommonSortOrder> messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.SortOrder,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForSortTerm(
			GetAllCurrentChatMessagesApiRequest request,
			IEnumMessageTransformer<ChatMessagesSortTerm> messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.SortTerm,
				messageTransformer);
		}

		public void ShouldSatisfyInvalidValidationForImages(
			AddChatMessageApiRequest request,
			IFormFileCollectionMessageTransformer messageTransformer)
		{
			problemDetails.ShouldSatisfyInvalidValidation(
				request,
				p => p.Form.Images,
				messageTransformer);
		}
	}
}
