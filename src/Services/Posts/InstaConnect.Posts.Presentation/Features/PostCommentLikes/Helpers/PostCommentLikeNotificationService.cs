using InstaConnect.Posts.Domain.Features.PostCommentLikes.Abstractions;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Requests;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Helpers;

internal class PostCommentLikeNotificationService : IPostCommentLikeNotificationService
{
	private readonly IHubContext<PostCommentLikeHub, IPostCommentLikeHubClient> _hubContext;

	public PostCommentLikeNotificationService(IHubContext<PostCommentLikeHub, IPostCommentLikeHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(PostCommentLikeAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostCommentLike.PostComment.UserId, request.PostCommentLike.UserId]).Added(request);
	}

	public async Task DeletedAsync(PostCommentLikeDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostCommentLike.PostComment.UserId, request.PostCommentLike.UserId]).Deleted(request);
	}
}
