using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;

[ApiController]
[ApiVersion(UserRoleRoutes.Version1)]
[Route(UserRoleRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class UserRoleCommandController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public UserRoleCommandController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// POST: api/users/5f0f2dd0-e957-4d72-8141-767a36fc6e95/roles
	[HttpPost]
	[Authorize(UserRoleAuthorizationPolicies.Add)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<AddUserRoleApiResponse>> AddAsync(
		AddUserRoleApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<AddUserRoleCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<AddUserRoleApiResponse>(commandResponse);

		return Ok(response);
	}

	// DELETE: api/users/5f0f2dd0-e957-4d72-8141-767a36fc6e95/roles/admin
	[HttpDelete(UserRoleRoutes.Id)]
	[Authorize(UserRoleAuthorizationPolicies.Delete)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult> DeleteAsync(
		DeleteUserRoleApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<DeleteUserRoleCommandRequest>(request);
		await _sender.SendAsync(commandRequest, cancellationToken);

		return NoContent();
	}
}
