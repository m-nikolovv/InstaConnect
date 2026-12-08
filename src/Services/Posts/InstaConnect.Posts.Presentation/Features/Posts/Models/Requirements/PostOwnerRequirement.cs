using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;

public record PostOwnerRequirement(string IdRouteKey) : IAuthorizationRequirement;
