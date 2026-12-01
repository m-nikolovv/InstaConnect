using InstaConnect.Posts.Domain.Features.Posts.Abstractions;
using InstaConnect.Posts.Domain.Features.Posts.Models.Requests;
using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Posts.Presentation.Features.Posts.Helpers;

internal class PostNotificationService : IPostNotificationService
{
	private readonly IHubContext<PostHub, IPostHubClient> _hubContext;

	public PostNotificationService(IHubContext<PostHub, IPostHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(PostAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.Post.UserId).Added(request);
	}

	public async Task UpdatedAsync(PostUpdatedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.Post.UserId).Updated(request);
	}

	public async Task DeletedAsync(PostDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.User(request.Post.UserId).Deleted(request);
	}
}
