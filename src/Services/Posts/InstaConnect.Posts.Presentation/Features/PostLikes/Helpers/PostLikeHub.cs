using InstaConnect.Posts.Presentation.Features.PostLikes.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Posts.Presentation.Features.PostLikes.Helpers;

[Authorize]
public class PostLikeHub : Hub<IPostLikeHubClient>;
