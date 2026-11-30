using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Posts.Presentation.Features.Posts.Helpers;

[Authorize]
public class PostHub : Hub<IPostHubClient>;
