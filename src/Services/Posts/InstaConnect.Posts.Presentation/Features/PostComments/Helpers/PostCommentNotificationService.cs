using InstaConnect.Posts.Domain.Features.PostComments.Abstractions;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Requests;
using InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Helpers;

internal class PostCommentNotificationService : IPostCommentNotificationService
{
	private readonly IHubContext<PostCommentHub, IPostCommentHubClient> _hubContext;

	public PostCommentNotificationService(IHubContext<PostCommentHub, IPostCommentHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(PostCommentAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostComment.Post.UserId, request.PostComment.UserId]).Added(request);
	}

	public async Task UpdatedAsync(PostCommentUpdatedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostComment.Post.UserId, request.PostComment.UserId]).Updated(request);
	}

	public async Task DeletedAsync(PostCommentDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostComment.Post.UserId, request.PostComment.UserId]).Deleted(request);
	}
}
