using InstaConnect.Posts.Application.Features.PostLikes.Queries.GetAll;
using InstaConnect.Posts.Application.Features.PostLikes.Queries.GetById;
using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Requests;
using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostLikes.Utilities;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Controllers.v1;

[ApiController]
[ApiVersion(PostLikeRoutes.Version1)]
[Route(PostLikeRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class PostLikeQueryController : ControllerBase
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public PostLikeQueryController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// GET: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/likes
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<GetAllPostLikesApiResponse>> GetAllAsync(
		GetAllPostLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var queryRequest = _mapper.Map<GetAllPostLikesQueryRequest>(request);
		var queryResponse = await _sender.SendAsync(queryRequest, cancellationToken);
		var response = _mapper.Map<GetAllPostLikesApiResponse>(queryResponse);

		return Ok(response);
	}

	// GET: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/likes/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpGet(PostLikeRoutes.Id)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<GetPostLikeByIdApiResponse>> GetByIdAsync(
		GetPostLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var queryRequest = _mapper.Map<GetPostLikeByIdQueryRequest>(request);
		var queryResponse = await _sender.SendAsync(queryRequest, cancellationToken);
		var response = _mapper.Map<GetPostLikeByIdApiResponse>(queryResponse);

		return Ok(response);
	}
}
