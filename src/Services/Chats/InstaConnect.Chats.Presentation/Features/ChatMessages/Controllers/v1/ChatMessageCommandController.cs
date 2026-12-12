using InstaConnect.Chats.Application.Features.ChatMessages.Commands.Add;
using InstaConnect.Chats.Application.Features.ChatMessages.Commands.Delete;
using InstaConnect.Chats.Application.Features.ChatMessages.Commands.Update;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Requests;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Controllers.v1;

[Authorize]
[ApiController]
[ApiVersion(ChatMessageRoutes.Version1)]
[Route(ChatMessageRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class ChatMessageCommandController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public ChatMessageCommandController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// POST: api/participants/current/chats/5f0f2dd0-e957-4d72-8141-767a36fc6e95/messages
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<AddChatMessageApiResponse>> AddAsync(
		AddChatMessageApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<AddChatMessageCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<AddChatMessageApiResponse>(commandResponse);

		return Ok(response);
	}

	// PUT: api/participants/current/chats/5f0f2dd0-e957-4d72-8141-767a36fc6e95/messages/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpPut(ChatMessageRoutes.Id)]
	[Authorize(ChatMessageAuthorizationPolicies.Update)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<UpdateChatMessageApiResponse>> UpdateAsync(
		UpdateChatMessageApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<UpdateChatMessageCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<UpdateChatMessageApiResponse>(commandResponse);

		return Ok(response);
	}

	// DELETE: api/participants/current/chats/5f0f2dd0-e957-4d72-8141-767a36fc6e95/messages/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpDelete(ChatMessageRoutes.Id)]
	[Authorize(ChatMessageAuthorizationPolicies.Delete)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult> DeleteCurrentAsync(
		DeleteCurrentChatMessageApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<DeleteChatMessageCommandRequest>(request);
		await _sender.SendAsync(commandRequest, cancellationToken);

		return NoContent();
	}
}
