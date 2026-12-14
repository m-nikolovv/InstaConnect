using InstaConnect.Chats.Domain.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Abstractions;
using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Helpers.Authorizations;

internal class ChatMessageOwnerAuthorizationHandler : AuthorizationHandler<IChatMessageOwnerRequirement, HttpContext>
{
	private readonly IChatMessageCommandRepository _repository;

	public ChatMessageOwnerAuthorizationHandler(IChatMessageCommandRepository repository)
	{
		_repository = repository;
	}

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		IChatMessageOwnerRequirement requirement,
		HttpContext resource)
	{
		var participantTwoId = resource.GetRouteString(requirement.ParticipantTwoIdRouteKey);
		var messageId = resource.GetRouteString(requirement.MessageIdRouteKey);
		var userId = context.User.GetId();

		if (participantTwoId.IsNullOrEmptyOrWhiteSpace() || messageId.IsNullOrEmptyOrWhiteSpace() || userId.IsNullOrEmptyOrWhiteSpace())
		{
			context.Succeed(requirement);

			return;
		}

		var chatMessage = await _repository.GetByIdAsync(new(new(new(userId!), new(participantTwoId!)), messageId!), resource.RequestAborted);

		if (chatMessage == null || chatMessage.IsOwnedByUser(new(userId!)))
		{
			context.Succeed(requirement);
		}
	}
}
