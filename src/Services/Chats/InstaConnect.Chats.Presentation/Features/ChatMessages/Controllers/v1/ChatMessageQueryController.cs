using InstaConnect.Chats.Application.Features.ChatMessages.Queries.GetAll;
using InstaConnect.Chats.Application.Features.ChatMessages.Queries.GetById;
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
public class ChatMessageQueryController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public ChatMessageQueryController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// GET: api/participants/current/chats/5f0f2dd0-e957-4d72-8141-767a36fc6e95/messages
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<GetAllCurrentChatMessagesApiResponse>> GetAllCurrentAsync(
		GetAllCurrentChatMessagesApiRequest request,
		CancellationToken cancellationToken)
	{
		var queryRequest = _mapper.Map<GetAllChatMessagesQueryRequest>(request);
		var queryResponse = await _sender.SendAsync(queryRequest, cancellationToken);
		var response = _mapper.Map<GetAllCurrentChatMessagesApiResponse>(queryResponse);

		return Ok(response);
	}

	// GET: api/participants/current/chats/5f0f2dd0-e957-4d72-8141-767a36fc6e95/messages/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpGet(ChatMessageRoutes.Id)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<GetCurrentChatMessageByIdApiResponse>> GetCurrentByIdAsync(
		GetCurrentChatMessageByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var queryRequest = _mapper.Map<GetChatMessageByIdQueryRequest>(request);
		var queryResponse = await _sender.SendAsync(queryRequest, cancellationToken);
		var response = _mapper.Map<GetCurrentChatMessageByIdApiResponse>(queryResponse);

		return Ok(response);
	}
}
