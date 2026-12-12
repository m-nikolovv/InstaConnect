using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;

[ApiController]
[ApiVersion(UserRoleRoutes.Version1)]
[Route(UserRoleRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class UserRoleQueryController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public UserRoleQueryController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// GET: api/users/5f0f2dd0-e957-4d72-8141-767a36fc6e95/roles
	[HttpGet]
	[Authorize(UserRoleAuthorizationPolicies.GetAll)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	public async Task<ActionResult<GetAllUserRolesApiResponse>> GetAllAsync(
		GetAllUserRolesApiRequest request,
		CancellationToken cancellationToken)
	{
		var queryRequest = _mapper.Map<GetAllUserRolesQueryRequest>(request);
		var queryResponse = await _sender.SendAsync(queryRequest, cancellationToken);

		var response = _mapper.Map<GetAllUserRolesApiResponse>(queryResponse);

		return Ok(response);
	}
}
