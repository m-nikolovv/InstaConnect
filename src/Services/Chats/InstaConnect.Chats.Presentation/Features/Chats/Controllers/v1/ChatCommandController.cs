using InstaConnect.Chats.Application.Features.Chats.Commands.Add;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Features.Chats.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Chats.Presentation.Features.Chats.Controllers.v1;

[Authorize]
[ApiController]
[ApiVersion(ChatRoutes.Version1)]
[Route(ChatRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class ChatCommandController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public ChatCommandController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// POST: api/participants/current/chats
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<AddChatApiResponse>> AddAsync(
		AddChatApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<AddChatCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<AddChatApiResponse>(commandResponse);

		return Ok(response);
	}
}
