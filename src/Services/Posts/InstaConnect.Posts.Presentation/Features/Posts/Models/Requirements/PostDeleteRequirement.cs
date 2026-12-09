using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;
using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;

public record PostDeleteRequirement(string IdRouteKey, ICollection<ApplicationClaims> AllowedRoles) : IPostOwnerRequirement, IRolesRequirement;
