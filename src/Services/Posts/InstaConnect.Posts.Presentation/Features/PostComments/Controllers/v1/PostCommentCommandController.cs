using InstaConnect.Posts.Application.Features.PostComments.Commands.Add;
using InstaConnect.Posts.Application.Features.PostComments.Commands.Delete;
using InstaConnect.Posts.Application.Features.PostComments.Commands.Update;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Requests;
using InstaConnect.Posts.Presentation.Features.PostComments.Utilities;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Controllers.v1;

[ApiController]
[ApiVersion(PostCommentRoutes.Version1)]
[Route(PostCommentRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class PostCommentCommandController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public PostCommentCommandController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// POST: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/comments
	[HttpPost]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<AddPostCommentApiResponse>> AddAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<AddPostCommentCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<AddPostCommentApiResponse>(commandResponse);

		return Ok(response);
	}

	// PUT: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/comments/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpPut(PostCommentRoutes.Id)]
	[Authorize(PostCommentAuthorizationPolicies.Update)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<UpdatePostCommentApiResponse>> UpdateAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<UpdatePostCommentCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<UpdatePostCommentApiResponse>(commandResponse);

		return Ok(response);
	}

	// DELETE: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/comments/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpDelete(PostCommentRoutes.Id)]
	[Authorize(PostCommentAuthorizationPolicies.Delete)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult> DeleteAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<DeletePostCommentCommandRequest>(request);
		await _sender.SendAsync(commandRequest, cancellationToken);

		return NoContent();
	}
}
