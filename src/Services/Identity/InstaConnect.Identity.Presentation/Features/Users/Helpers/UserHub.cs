
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Identity.Presentation.Features.Users.Helpers;

[Authorize]
public class UserHub : Hub<IUserHubClient>;
