using InstaConnect.Identity.Presentation.Features.UserRoles.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Helpers;

[Authorize]
public class UserRoleHub : Hub<IUserRoleHubClient>;
