using InstaConnect.Follows.Application.Features.Follows.Commands.Add;
using InstaConnect.Follows.Application.Features.Follows.Commands.Delete;
using InstaConnect.Follows.Presentation.Features.Follows.Models.Requests;
using InstaConnect.Follows.Presentation.Features.Follows.Models.Responses;
using InstaConnect.Follows.Presentation.Features.Follows.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Follows.Presentation.Features.Follows.Controllers.v1;

[ApiController]
[ApiVersion(FollowRoutes.Version1)]
[Route(FollowRoutes.CurrentResource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class FollowCommandController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public FollowCommandController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// POST: api/followers/current/follows
	[HttpPost]
	[Authorize]
	public async Task<ActionResult<AddFollowApiResponse>> AddAsync(
		AddFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<AddFollowCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<AddFollowApiResponse>(commandResponse);

		return Created((string?)null, response);
	}

	// DELETE: api/followers/current/follows/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpDelete(FollowRoutes.Id)]
	[Authorize]
	public async Task<ActionResult> DeleteCurrentAsync(
		DeleteCurrentFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<DeleteFollowCommandRequest>(request);
		await _sender.SendAsync(commandRequest, cancellationToken);

		return NoContent();
	}
}
