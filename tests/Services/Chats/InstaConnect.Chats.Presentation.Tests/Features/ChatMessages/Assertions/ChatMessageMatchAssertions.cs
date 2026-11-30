using InstaConnect.Chats.Events.Features.ChatMessages.Models;
using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Entities;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Tests.Features.ChatMessages.Assertions;
using InstaConnect.Chats.Tests.Features.Chats.Assertions;
using InstaConnect.Chats.Tests.Features.Users.Assertions;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Assertions;

public static class ChatMessageMatchAssertions
{
	extension(AddChatMessageApiResponse response)
	{
		public void ShouldSatisfy(
		AddChatMessageApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldSatisfy(p => p.Matches(request, chatMessage));
		}
	}

	extension(UpdateChatMessageApiResponse response)
	{
		public void ShouldSatisfy(
		UpdateChatMessageApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldSatisfy(p => p.Matches(request, chatMessage));
		}
	}

	extension(GetChatMessageByIdApiResponse response)
	{
		public void ShouldSatisfy(
		GetChatMessageByIdApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldSatisfy(p => p.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(GetChatMessageByIdApiRequest request, ChatMessage chatMessage)
		{
			response.ShouldSatisfy(p => p.MatchesInverted(request, chatMessage));
		}
	}

	extension(GetAllChatMessagesApiResponse response)
	{
		public void ShouldSatisfy(
		GetAllChatMessagesApiRequest request,
		Chat chat,
		ICollection<ChatMessage> chatMessages)
		{
			response.ShouldSatisfy(p => p.Matches(request, chat, chatMessages));
		}

		public void ShouldSatisfy(
			GetAllChatMessagesApiRequest request,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			ISortEnumTermTransformer<ChatMessage> termTransformer)
		{
			response.ShouldSatisfy(p => p.Matches(request, chat, chatMessages, termTransformer));
		}

		public void ShouldSatisfyInverted(GetAllChatMessagesApiRequest request, Chat chat, ICollection<ChatMessage> chatMessages)
		{
			response.ShouldSatisfy(p => p.MatchesInverted(request, chat, chatMessages));
		}

		public void ShouldSatisfyInverted(GetAllChatMessagesApiRequest request, Chat chat, ICollection<ChatMessage> chatMessages, ISortEnumTermTransformer<ChatMessage> termTransformer)
		{
			response.ShouldSatisfy(p => p.MatchesInverted(request, chat, chatMessages, termTransformer));
		}
	}

	extension(ActionResult<AddChatMessageApiResponse> response)
	{
		public void ShouldSatisfy(
		AddChatMessageApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, chatMessage));
		}
	}

	extension(ActionResult<UpdateChatMessageApiResponse> response)
	{
		public void ShouldSatisfy(
		UpdateChatMessageApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, chatMessage));
		}
	}

	extension(ActionResult<GetChatMessageByIdApiResponse> response)
	{
		public void ShouldSatisfy(
		GetChatMessageByIdApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			GetChatMessageByIdApiRequest request,
			ChatMessage chatMessage)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.MatchesInverted(request, chatMessage));
		}
	}

	extension(ActionResult<GetAllChatMessagesApiResponse> response)
	{
		public void ShouldSatisfy(
		GetAllChatMessagesApiRequest request,
		Chat chat,
		ICollection<ChatMessage> chatMessages)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, chat, chatMessages));
		}

		public void ShouldSatisfy(
			GetAllChatMessagesApiRequest request,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			ISortEnumTermTransformer<ChatMessage> termTransformer)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, chat, chatMessages, termTransformer));
		}

		public void ShouldSatisfyInverted(
			GetAllChatMessagesApiRequest request,
			Chat chat,
			ICollection<ChatMessage> chatMessages)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.MatchesInverted(request, chat, chatMessages));
		}

		public void ShouldSatisfyInverted(
			GetAllChatMessagesApiRequest request,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			ISortEnumTermTransformer<ChatMessage> termTransformer)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.MatchesInverted(request, chat, chatMessages, termTransformer));
		}
	}

	extension(ChatMessage chatMessage)
	{
		public void ShouldSatisfy(AddChatMessageApiRequest request)
		{
			chatMessage.ShouldSatisfy(p => p.Matches(request));
		}

		public void ShouldSatisfy(UpdateChatMessageApiRequest request)
		{
			chatMessage.ShouldSatisfy(p => p.Matches(request));
		}

		public void ShouldSatisfyInverted(AddChatMessageApiRequest request)
		{
			chatMessage.ShouldSatisfy(p => p.MatchesInverted(request));
		}

		public void ShouldSatisfyInverted(UpdateChatMessageApiRequest request)
		{
			chatMessage.ShouldSatisfy(p => p.MatchesInverted(request));
		}
	}

	extension(ICollection<ChatMessageImage> chatMessageImages)
	{
		public void ShouldSatisfy(AddChatMessageApiRequest request)
		{
			chatMessageImages.ShouldSatisfy(p => p.Matches(request));
		}

		public void ShouldSatisfyInverted(AddChatMessageApiRequest request)
		{
			chatMessageImages.ShouldSatisfy(p => p.MatchesInverted(request));
		}
	}

	extension(ChatMessageAddedNotificationRequest r)
	{
		public void ShouldSatisfy(
			AddChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			AddChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.MatchesInverted(request, chatMessage));
		}
	}

	extension(ChatMessageUpdatedNotificationRequest r)
	{
		public void ShouldSatisfy(
			UpdateChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			UpdateChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.MatchesInverted(request, chatMessage));
		}
	}

	extension(ChatMessageDeletedNotificationRequest r)
	{
		public void ShouldSatisfy(
			DeleteChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			DeleteChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.MatchesInverted(request, chatMessage));
		}
	}

	extension(ChatMessageResponse? response)
	{
		public void ShouldSatisfy(
		GetChatMessageByIdApiRequest request,
		ChatMessage chatMessage)
		{
			response.ShouldSatisfy(p => p.Matches(request, chatMessage));
		}
	}

	extension(ChatMessageAddedEventRequest r)
	{
		public void ShouldSatisfy(
			AddChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			AddChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.MatchesInverted(request, chatMessage));
		}
	}

	extension(ChatMessageUpdatedEventRequest r)
	{
		public void ShouldSatisfy(
			UpdateChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			UpdateChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.MatchesInverted(request, chatMessage));
		}
	}

	extension(ChatMessageDeletedEventRequest r)
	{
		public void ShouldSatisfy(
			DeleteChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.Matches(request, chatMessage));
		}

		public void ShouldSatisfyInverted(
			DeleteChatMessageApiRequest request,
			ChatMessage chatMessage)
		{
			r.ShouldSatisfy(f => f.MatchesInverted(request, chatMessage));
		}
	}
}
