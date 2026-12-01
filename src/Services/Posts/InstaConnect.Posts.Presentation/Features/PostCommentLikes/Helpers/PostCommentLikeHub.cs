using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Helpers;

[Authorize]
public class PostCommentLikeHub : Hub<IPostCommentLikeHubClient>;
