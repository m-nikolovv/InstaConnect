using InstaConnect.Identity.Presentation.Features.UserClaims.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Helpers;

[Authorize]
public class UserClaimHub : Hub<IUserClaimHubClient>;
