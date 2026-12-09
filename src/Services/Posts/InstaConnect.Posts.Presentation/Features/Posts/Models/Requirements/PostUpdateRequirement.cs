using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;

public record PostUpdateRequirement(string IdRouteKey) : IPostOwnerRequirement;
